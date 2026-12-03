export function blockingLevel(gate, rule) {
  return gate.ruleBlockOn[rule] ?? gate.blockOn;
}

export function blockingBound(sources, rule) {
  const bounds = sources.thresholds[rule];
  const onlyHigh = blockingLevel(sources.gate, rule) === "high";
  const bound = onlyHigh ? bounds?.high : (bounds?.medium ?? bounds?.high);
  if (!Number.isInteger(bound)) {
    throw new Error(`scanner thresholds: no blocking bound for ${rule}`);
  }
  return bound;
}

// A formatter width replaces the medium bound, and the high bound only
// when the width is wider, as the scanner's line-length rule does.
export function lineLimit(sources, file) {
  const { width } = sources.widthOf(file);
  const bound = blockingBound(sources, "line-length");
  const onlyHigh = blockingLevel(sources.gate, "line-length") === "high";
  return onlyHigh ? Math.max(width ?? 0, bound) : (width ?? bound);
}
