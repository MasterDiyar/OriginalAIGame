shader_type canvas_item;
render_mode unshaded;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
uniform vec2 shadow_offset = vec2(-4.0, 4.0);
uniform vec4 shadow_color : source_color = vec4(0.0, 0.0, 0.0, 0.35);

void fragment() {
	vec4 tex = textureLod(screen_texture, SCREEN_UV, 0.0);
	if (tex.a > 0.0001) {
		tex.rgb /= tex.a;
	}

	vec2 shadow_uv = SCREEN_UV - shadow_offset * SCREEN_PIXEL_SIZE;
	float shadow_alpha = textureLod(screen_texture, shadow_uv, 0.0).a;
	vec4 shadow = vec4(shadow_color.rgb, shadow_alpha * shadow_color.a);

	float out_alpha = tex.a + shadow.a * (1.0 - tex.a);
	vec3 out_rgb = (tex.rgb * tex.a + shadow.rgb * shadow.a * (1.0 - tex.a)) / max(out_alpha, 0.0001);

	COLOR = vec4(out_rgb, out_alpha);
}