// Which points of a part's surface face space, for the marks that only the
// years in the ring leave there. A point faces space unless the point
// indoor_reach metres out from it along the surface's outward normal lies in
// one of the spaces the hull closes in that the part borders. Core's
// Weathering states the same rule, and PassIndoors gives each pass the spaces
// of its parts.

// How many spaces the part borders, and the low and high corner of each, in the
// mesh's own frame, which is the ship's.
uniform int indoors = 0;
uniform vec3 indoor_low[4];
uniform vec3 indoor_high[4];
uniform float indoor_reach = 0.03;

bool faces_space(vec3 at, vec3 facing) {
	vec3 probe = at + normalize(facing) * indoor_reach;
	for (int i = 0; i < 4; i++) {
		bool within = all(greaterThanEqual(probe, indoor_low[i]))
			&& all(lessThanEqual(probe, indoor_high[i]));
		if (i < indoors && within) {
			return false;
		}
	}
	return true;
}
