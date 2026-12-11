shader_type canvas_item;

group_uniforms Recolor;
uniform sampler2D palette_tex : source_color, filter_nearest, repeat_disable;
uniform sampler2D dither_tex : filter_nearest;
uniform int color_count : hint_range(2, 64) = 4;

group_uniforms Tweaks;
uniform bool match_by_brightness = false;
uniform float brightness : hint_range(-0.5, 0.5) = 0.0;
uniform float contrast : hint_range(0.0, 3.0) = 1.0;
uniform float dither_strength : hint_range(0.0, 1.0) = 1.0;
uniform int dither_scale : hint_range(1, 8) = 1;
uniform int pixel_size : hint_range(1, 16) = 1;
uniform float effect_mix : hint_range(0.0, 1.0) = 1.0;

group_uniforms Outline;
uniform vec4 outline_color : source_color = vec4(1.0);
uniform float width : hint_range(0, 10) = 1.0;
uniform int pattern : hint_range(0, 2) = 0; // diamond, circle, square
uniform bool inside = false;
uniform bool add_margins = true; // only useful when inside is false

void vertex() {
	if (add_margins) {
		VERTEX += (UV * 2.0 - 1.0) * width;
	}
}

// Center of the pixelated block that uv falls in
vec2 snap_uv(vec2 uv, vec2 ps) {
	return (floor(uv / ps / float(pixel_size)) + 0.5) * float(pixel_size) * ps;
}

vec3 palette_color(int i) {
	return texture(palette_tex, vec2((float(i) + 0.5) / float(color_count), 0.5)).rgb;
}

vec3 recolor(vec3 original, ivec2 pixel) {
	vec3 col = clamp((original - 0.5) * contrast + 0.5 + brightness, 0.0, 1.0);
	vec3 first = vec3(0.0);
	vec3 second = vec3(0.0);
	float amount = 0.0;

	if (match_by_brightness) {
		float pos = dot(col, vec3(0.299, 0.587, 0.114)) * float(color_count - 1);
		int i = int(floor(pos));
		first = palette_color(i);
		second = palette_color(min(i + 1, color_count - 1));
		amount = fract(pos);
	} else {
		float d1 = 100.0;
		float d2 = 100.0;
		for (int i = 0; i < color_count; i++) {
			vec3 c = palette_color(i);
			float d = distance(col, c);
			if (d < d1) {
				second = first;
				d2 = d1;
				first = c;
				d1 = d;
			} else if (d < d2) {
				second = c;
				d2 = d;
			}
		}
		vec3 line = second - first;
		amount = clamp(dot(col - first, line) / max(dot(line, line), 0.0001), 0.0, 1.0);
	}

	ivec2 cell = (pixel / (pixel_size * dither_scale)) % textureSize(dither_tex, 0);
	float threshold = mix(0.5, texelFetch(dither_tex, cell, 0).r * 0.998 + 0.001, dither_strength);
	vec3 result = amount > threshold ? second : first;
	return mix(original, result, effect_mix);
}

bool has_contrary_neighbour(vec2 uv, vec2 ps, sampler2D tex) {
	for (float i = -ceil(width); i <= ceil(width); i++) {
		float x = abs(i) > width ? width * sign(i) : i;
		float offset = width;

		if (pattern == 0) {
			offset = width - abs(x);
		} else if (pattern == 1) {
			offset = floor(sqrt(pow(width + 0.5, 2.0) - x * x));
		}

		for (float j = -ceil(offset); j <= ceil(offset); j++) {
			float y = abs(j) > offset ? offset * sign(j) : j;
			vec2 xy = uv + ps * vec2(x, y);

			if ((xy != clamp(xy, vec2(0.0), vec2(1.0)) || texture(tex, snap_uv(xy, ps)).a <= 0.0) == inside) {
				return true;
			}
		}
	}
	return false;
}

void fragment() {
	vec2 uv = UV;

	if (add_margins) {
		vec2 margin_ps = vec2(1.0) / (vec2(1.0) / TEXTURE_PIXEL_SIZE + vec2(width * 2.0));
		uv = (uv - margin_ps * width) * TEXTURE_PIXEL_SIZE / margin_ps;
	}

	COLOR = vec4(0.0);

	if (uv == clamp(uv, vec2(0.0), vec2(1.0))) {
		vec4 tex = texture(TEXTURE, snap_uv(uv, TEXTURE_PIXEL_SIZE));
		ivec2 pixel = ivec2(uv / TEXTURE_PIXEL_SIZE);
		COLOR = vec4(recolor(tex.rgb, pixel), tex.a);
	}

	if (width > 0.0 && (COLOR.a > 0.0) == inside && has_contrary_neighbour(uv, TEXTURE_PIXEL_SIZE, TEXTURE)) {
		COLOR.rgb = inside ? mix(COLOR.rgb, outline_color.rgb, outline_color.a) : outline_color.rgb;
		COLOR.a += (1.0 - COLOR.a) * outline_color.a;
	}
}