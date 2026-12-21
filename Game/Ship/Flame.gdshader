shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_disabled, fog_disabled;

#include "res://Game/Ship/AxisBillboard.gdshaderinc"

// One tongue of flame, drawn on a particle: a round belly at the foot narrowing to a tip, soft at its edge, hot in
// the middle, and swaying as it flickers. It stands on the world's Y axis. The particle's colour is the flame's
// colour as it ages, and its alpha is how much of the tongue is left.
uniform float lick = 0.3;
uniform float flicker = 7.0;

void vertex() {
	MODELVIEW_MATRIX = VIEW_MATRIX * axis_billboard(MODEL_MATRIX, INV_VIEW_MATRIX, vec3(0.0, 1.0, 0.0));
	MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
}

void fragment() {
	float rise = 1.0 - UV.y;
	float phase = (MODEL_MATRIX[3].x + MODEL_MATRIX[3].z) * 9.0;
	float across = ((UV.x - 0.5) * 2.0) - (sin((rise * 5.0) + (TIME * flicker) + phase) * lick * rise);
	float belly = sqrt(max(1.0 - pow((0.3 - rise) / 0.3, 2.0), 0.0));
	float tip = pow(max(1.0 - ((rise - 0.3) / 0.7), 0.0), 1.4);
	float width = max(rise < 0.3 ? belly : tip, 0.02);
	float edge = abs(across) / width;
	float body = 1.0 - smoothstep(0.3, 1.0, edge);
	float heat = (1.0 - smoothstep(0.0, 0.7, edge)) * (1.0 - (rise * 0.6));
	ALBEDO = mix(COLOR.rgb, vec3(1.0, 0.68, 0.18), heat * 0.7);
	ALPHA = body * COLOR.a;
}
