// The ice that crusted over a plate in its years adrift in the ring, drawn over
// the plate's own surface where it faces space: a thin pale frost over all of
// that, and a thick white-blue crust in wide patches that covers most of it.
// The pattern follows the mesh's own corners, so it moves with the part and its
// slices.
shader_type spatial;
render_mode blend_mix, depth_draw_never, cull_back;

uniform vec4 frost : source_color = vec4(0.72, 0.82, 0.92, 1.0);
uniform vec4 crust : source_color = vec4(0.9, 0.95, 1.0, 1.0);
// How many patches of crust run across a metre.
uniform float scale = 1.2;
// How much of the surface the thin frost hides where there is no crust.
uniform float cover : hint_range(0.0, 1.0) = 0.15;
// Where in the noise the crust turns thick. Lower covers more of the plate.
uniform float solid = 0.43;
// How much of the surface the thick crust hides.
uniform float thick : hint_range(0.0, 1.0) = 0.9;
// How many grains of frost run across a metre, and how far they lift the light.
uniform float grain = 30.0;
uniform float bumps = 0.35;

varying vec3 local;
varying vec3 face;

void vertex() {
	local = VERTEX;
	face = NORMAL;
}

#include "res://Game/Ship/ShipNoise.gdshaderinc"
#include "res://Game/Ship/Outdoors.gdshaderinc"

// The crust's height at a point, for the light its lumps catch.
float height(vec3 p) {
	return fbm(p * grain);
}

void fragment() {
	if (!faces_space(local, face)) {
		discard;
	}
	float n = fbm(local * scale);
	float crusted = smoothstep(solid - 0.06, solid + 0.03, n);
	float g = height(local);
	ALBEDO = mix(frost.rgb, crust.rgb, crusted) * (0.88 + 0.24 * g);
	METALLIC = 0.0;
	ROUGHNESS = mix(0.75, 0.4, crusted);
	SPECULAR = 0.5;
	vec3 e = vec3(0.01, 0.0, 0.0);
	vec3 slope = vec3(
		height(local + e.xyy) - height(local - e.xyy),
		height(local + e.yxy) - height(local - e.yxy),
		height(local + e.yyx) - height(local - e.yyx));
	vec3 tilt = (VIEW_MATRIX * (MODEL_MATRIX * vec4(slope, 0.0))).xyz;
	NORMAL = normalize(NORMAL - tilt * bumps * crusted);
	ALPHA = mix(cover, thick, crusted);
}
