// The fluid that leaked out of a pipe and froze around the leak: glassy ice in
// the fluid's own colour, which the mesh carries as its vertex colour, paler
// at its edges where the light runs through less of it, under patches of
// white frost. The pattern follows the mesh's own corners, so it
// moves with the part.
shader_type spatial;
render_mode cull_back;

uniform vec4 frost : source_color = vec4(0.93, 0.97, 1.0, 1.0);
// How much of the fluid's colour the clear ice keeps over the frost's.
uniform float tint = 0.75;
// How many frost patches run across a metre.
uniform float scale = 9.0;
// Where in the noise the frost lies. Lower frosts more of the ice.
uniform float frosted = 0.62;
// How brightly the ice gives back the light it scatters inside it, so it
// stays clear in the shade under the hull.
uniform float glow = 0.35;
// How far the ice's ripples tilt the light.
uniform float bumps = 1.5;
// How much paler the ice is at its edges, seen side on.
uniform float edges = 0.6;

varying vec3 local;

void vertex() {
	local = VERTEX;
}

#include "res://Game/Ship/ShipNoise.gdshaderinc"

void fragment() {
	float side_on = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.0);
	float n = fbm(local * scale);
	float white = smoothstep(frosted - 0.08, frosted + 0.08, n);
	vec3 e = vec3(0.01, 0.0, 0.0);
	vec3 slope = vec3(
		fbm((local + e.xyy) * scale) - fbm((local - e.xyy) * scale),
		fbm((local + e.yxy) * scale) - fbm((local - e.yxy) * scale),
		fbm((local + e.yyx) * scale) - fbm((local - e.yyx) * scale)) / (2.0 * e.x);
	vec3 tilt = (VIEW_MATRIX * (MODEL_MATRIX * vec4(slope, 0.0))).xyz;
	NORMAL = normalize(NORMAL - tilt * bumps * 0.01);
	vec3 ice = mix(mix(frost.rgb, COLOR.rgb, tint), frost.rgb, side_on * edges);
	ALBEDO = mix(ice, frost.rgb, white);
	METALLIC = 0.0;
	ROUGHNESS = mix(0.05, 0.55, white);
	SPECULAR = 0.8;
	CLEARCOAT = 1.0 - white;
	CLEARCOAT_ROUGHNESS = 0.05;
	EMISSION = ALBEDO * glow;
}
