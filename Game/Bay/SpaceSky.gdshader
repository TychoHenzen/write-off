// The sky around the asteroid: stars, the gas giant Orrin, the ring the asteroid
// sits in and the sun. The ring is seen from inside, as a thin bright band along
// its plane that runs through the planet's equator and on round the whole sky.
// The sun is wherever the first directional light shines from.
shader_type sky;

uniform vec3 space_color : source_color = vec3(0.002, 0.003, 0.006);
uniform vec3 planet_direction = vec3(-0.4037, 0.1794, 0.8971);
uniform float planet_angular_radius = 0.45;
// The ring plane's normal, which is also the planet's axis.
uniform vec3 ring_pole = vec3(0.3518, 0.9356, -0.0288);
uniform vec3 planet_light : source_color = vec3(0.86, 0.69, 0.5);
uniform vec3 planet_dark : source_color = vec3(0.45, 0.29, 0.21);
uniform float planet_night = 0.012;
// The ring's inner and outer edges, in planet radii.
uniform float ring_inner = 1.35;
uniform float ring_outer = 3.4;
uniform vec3 ring_color : source_color = vec3(0.92, 0.87, 0.78);
// How much ring the eye sees through straight across the plane.
uniform float ring_depth = 0.006;
// The ring's brightness looking away from the planet, against toward it.
uniform float ring_far_side = 0.3;
uniform float ring_shadow_strength = 0.75;
uniform vec3 sun_color : source_color = vec3(1.0, 0.95, 0.86);
uniform float sun_angular_radius = 0.012;
uniform float sun_energy = 14.0;
uniform float star_cells = 150.0;
uniform float star_chance = 0.012;
uniform float star_energy = 1.6;
uniform float dust_cells = 320.0;
uniform float dust_chance = 0.03;
uniform float dust_energy = 0.35;
// 1 while the station is in the planet's shadow: no sun, the planet dark and only
// a faint share of the ring's light, which is the ring-shine.
uniform float shadowed = 0.0;
uniform float ring_shine = 0.15;

vec3 hash33(vec3 p) {
	p = fract(p * vec3(0.1031, 0.103, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.xxy + p.yxx) * p.zyx);
}

vec3 stars(vec3 eye, float cells, float chance, float energy) {
	vec3 at = eye * cells;
	vec3 cell = floor(at);
	vec3 pick = hash33(cell);
	vec3 jitter = hash33(cell + 17.0) - 0.5;
	float away = length(at - cell - 0.5 - jitter * 0.4);
	float point = smoothstep(0.42, 0.0, away) * step(pick.x, chance);
	vec3 tint = mix(vec3(0.72, 0.8, 1.0), vec3(1.0, 0.86, 0.7), pick.y);
	return tint * point * energy * (0.25 + pick.z);
}

// How far along the eye's ray the planet's surface is, or -1 when it misses.
float planet_hit(vec3 eye, vec3 center) {
	float along = dot(eye, center);
	float h = along * along - dot(center, center) + 1.0;
	return h < 0.0 ? -1.0 : along - sqrt(h);
}

// 1 where sunlight reaches the planet's surface past the ring, less in its shadow.
float ring_shadow(vec3 normal, vec3 sun) {
	float t = -dot(normal, ring_pole) / dot(sun, ring_pole);
	float r = length(normal + sun * t);
	float inside = step(0.0, t) * step(ring_inner, r) * step(r, ring_outer);
	return 1.0 - inside * ring_shadow_strength;
}

vec3 planet_color(vec3 normal, vec3 eye, vec3 sun) {
	float lat = dot(normal, ring_pole);
	float wave = 0.5 * sin(lat * 11.0 * PI) + 0.3 * sin(lat * 27.0 * PI + 1.3)
		+ 0.2 * sin(lat * 5.0 * PI + 0.4);
	vec3 albedo = mix(planet_dark, planet_light, wave * 0.5 + 0.5);
	float lit = smoothstep(-0.04, 0.3, dot(normal, sun)) * ring_shadow(normal, sun);
	float limb = mix(0.55, 1.0, sqrt(max(dot(normal, -eye), 0.0)));
	return albedo * (lit * limb * (1.0 - shadowed) + planet_night);
}

float ring_band(vec3 eye) {
	float across = dot(eye, ring_pole);
	vec3 flat_eye = normalize(eye - ring_pole * across + 1e-5);
	float toward = dot(flat_eye, planet_direction) * 0.5 + 0.5;
	float seen = 1.0 - exp(-ring_depth / max(abs(across), 1e-4));
	return seen * mix(ring_far_side, 1.0, toward);
}

void sky() {
	vec3 eye = EYEDIR;
	vec3 sun = LIGHT0_ENABLED ? LIGHT0_DIRECTION : vec3(0.433, 0.5, 0.75);
	vec3 center = planet_direction / sin(planet_angular_radius);
	float hit = planet_hit(eye, center);
	vec3 color = space_color + stars(eye, star_cells, star_chance, star_energy)
		+ stars(eye, dust_cells, dust_chance, dust_energy);
	if (hit > 0.0) {
		color = planet_color(normalize(eye * hit - center), eye, sun);
	}
	float shine = mix(1.0, ring_shine, shadowed);
	color += ring_color * ring_band(eye) * (hit > 0.0 ? 0.6 : 1.0) * shine;
	float facing = dot(eye, sun);
	float disc = smoothstep(cos(sun_angular_radius), cos(sun_angular_radius * 0.7), facing);
	float glow = pow(max(facing, 0.0), 900.0) * 0.5;
	color += sun_color * (disc * sun_energy + glow) * step(hit, 0.0) * (1.0 - shadowed);
	COLOR = color;
}
