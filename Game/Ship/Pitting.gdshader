// The pits micrometeorites punched in a plate in its years adrift in the ring,
// drawn over the plate's own surface and any ice on it where it faces space:
// small dark craters of many sizes, each with a pale raised lip, scattered
// across it. Each crater is a ball in the mesh's own frame, cut by the surface,
// so the pits move with the part and its slices and a slice through one leaves
// half a crater.
shader_type spatial;
render_mode blend_mix, depth_draw_never, cull_back;

uniform vec4 crater : source_color = vec4(0.04, 0.04, 0.05, 1.0);
uniform vec4 lip : source_color = vec4(0.62, 0.64, 0.68, 1.0);
// How many cells run across a metre for the small pits and for the large
// craters. Each cell holds at most one.
uniform float fine = 9.0;
uniform float coarse = 3.0;
// The share of cells that hold a pit, for the small pits and the large craters.
uniform float fine_share : hint_range(0.0, 1.0) = 0.4;
uniform float coarse_share : hint_range(0.0, 1.0) = 0.3;
// The radius of the largest pit, as a share of its cell.
uniform float size : hint_range(0.0, 0.5) = 0.42;
// How wide the lip is, as a share of the pit's radius, and how far a pit's
// slope tilts the light.
uniform float rim = 0.3;
uniform float depth = 1.2;

varying vec3 local;
varying vec3 face;

void vertex() {
	local = VERTEX;
	face = NORMAL;
}

#include "res://Game/Ship/ShipNoise.gdshaderinc"
#include "res://Game/Ship/Outdoors.gdshaderinc"

// The nearest pit to p in a grid of `cells` a metre, where `share` of the cells
// hold one: xyz is the way from its middle to p, in metres, and w is that
// distance as a share of its radius.
vec4 nearest(vec3 p, float cells, float share) {
	vec3 q = p * cells;
	vec3 home = floor(q);
	vec4 best = vec4(0.0, 0.0, 0.0, 1e9);
	for (int x = -1; x <= 1; x++) {
		for (int y = -1; y <= 1; y++) {
			for (int z = -1; z <= 1; z++) {
				vec3 cell = home + vec3(float(x), float(y), float(z));
				if (hash(cell + 7.13) > share) {
					continue;
				}
				vec3 middle = cell + vec3(hash(cell), hash(cell + 3.31), hash(cell + 5.77));
				float radius = size * (0.35 + 0.65 * hash(cell + 9.91));
				vec3 away = q - middle;
				float reach = length(away) / radius;
				if (reach < best.w) {
					best = vec4(away / cells, reach);
				}
			}
		}
	}
	return best;
}

void fragment() {
	if (!faces_space(local, face)) {
		discard;
	}
	vec4 small = nearest(local, fine, fine_share);
	vec4 large = nearest(local + vec3(11.3, 4.7, 2.9), coarse, coarse_share);
	vec4 pit = large.w < small.w ? large : small;
	float inside = 1.0 - smoothstep(0.9, 1.0, pit.w);
	float raised = smoothstep(1.0, 1.05, pit.w) * (1.0 - smoothstep(1.0 + rim * 0.5, 1.0 + rim, pit.w));
	// Darkest at the bottom of the bowl, and lighter up its walls.
	ALBEDO = mix(mix(crater.rgb, lip.rgb, 0.25 * pit.w * pit.w), lip.rgb, raised);
	METALLIC = 0.0;
	ROUGHNESS = 0.9;
	SPECULAR = 0.3;
	// A bowl's walls face its middle, and its lip faces away from it, along the surface.
	vec3 along = pit.xyz - dot(pit.xyz, face) * face;
	vec3 way = along / max(length(along), 1e-5);
	vec3 tilt = (VIEW_MATRIX * (MODEL_MATRIX * vec4(way, 0.0))).xyz;
	NORMAL = normalize(NORMAL - tilt * depth * (inside * pit.w - raised * 0.5));
	ALPHA = max(inside * 0.95, raised * 0.7);
}
