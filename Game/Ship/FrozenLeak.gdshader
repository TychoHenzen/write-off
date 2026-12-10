// The fluid that leaked out of a pipe and froze there, drawn around the pipe:
// pale lumps of ice that stand proud of its surface and run down its sides in
// drips, with the pipe's own colour showing between them. The pattern follows the
// mesh's own corners, so it moves with the part and its slices.
shader_type spatial;
render_mode blend_mix, depth_draw_never, cull_back;

uniform vec4 ice : source_color = vec4(0.93, 0.97, 1.0, 1.0);
uniform vec4 shade : source_color = vec4(0.74, 0.84, 0.94, 1.0);
// How brightly the ice gives back the light it scatters inside it, so it stays
// pale in the shade under the hull.
uniform float glow = 0.35;
// In metres: how far the ice stands proud of the pipe. Each face moves out on
// its own, which opens a gap this wide along each edge of the pipe.
uniform float swell = 0.02;
// How many lumps run across a metre, and how many times longer they run up and
// down than across, so they hang off the pipe as drips.
uniform float scale = 4.0;
uniform float stretch = 2.0;
// Where in the noise the fluid froze. Lower covers more of the pipe.
uniform float solid = 0.36;
// How far a lump's curve tilts the light.
uniform float bumps = 2.5;

varying vec3 local;

void vertex() {
	local = VERTEX;
	VERTEX += NORMAL * swell;
}

#include "res://Game/Ship/ShipNoise.gdshaderinc"

float lumps(vec3 p) {
	return fbm(p * scale / vec3(1.0, stretch, 1.0));
}

void fragment() {
	float n = lumps(local);
	float frozen = smoothstep(solid - 0.03, solid + 0.03, n);
	vec3 e = vec3(0.02, 0.0, 0.0);
	vec3 slope = vec3(
		lumps(local + e.xyy) - lumps(local - e.xyy),
		lumps(local + e.yxy) - lumps(local - e.yxy),
		lumps(local + e.yyx) - lumps(local - e.yyx)) / (2.0 * e.x);
	vec3 tilt = (VIEW_MATRIX * (MODEL_MATRIX * vec4(slope, 0.0))).xyz;
	NORMAL = normalize(NORMAL - tilt * bumps * 0.1);
	// Thick ice in the middle of a lump is the palest.
	ALBEDO = mix(shade.rgb, ice.rgb, smoothstep(solid, solid + 0.2, n));
	METALLIC = 0.0;
	ROUGHNESS = 0.25;
	SPECULAR = 0.7;
	EMISSION = ALBEDO * glow;
	ALPHA = frozen * 0.95;
}
