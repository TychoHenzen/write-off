shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_disabled, fog_disabled;

#include "res://Game/Ship/AxisBillboard.gdshaderinc"

// One streak of the air rushing out of a blown-out room, drawn on a particle: soft at its sides and at both ends. It
// lies along its own Y axis, which the jet points the way the air goes. The particle's colour and alpha fade it out.
void vertex() {
	MODELVIEW_MATRIX = VIEW_MATRIX * axis_billboard(MODEL_MATRIX, INV_VIEW_MATRIX, normalize(MODEL_MATRIX[1].xyz));
	MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
}

void fragment() {
	vec2 from_middle = abs((UV - 0.5) * 2.0);
	ALBEDO = COLOR.rgb;
	ALPHA = (1.0 - smoothstep(0.0, 1.0, from_middle.x)) * (1.0 - smoothstep(0.5, 1.0, from_middle.y)) * COLOR.a;
}
