import { createHash } from "node:crypto";

/**
 * SHA-256 of a file, with CRLF read as LF unless the file holds a NUL
 * byte, so a CRLF checkout hashes like the fork's blob.
 */
export function contentHash(bytes) {
  let data = bytes;
  if (!bytes.includes(0)) {
    const out = Buffer.allocUnsafe(bytes.length);
    let n = 0;
    for (let i = 0; i < bytes.length; i++) {
      if (bytes[i] === 13 && bytes[i + 1] === 10) continue;
      out[n++] = bytes[i];
    }
    data = out.subarray(0, n);
  }
  return createHash("sha256").update(data).digest("hex");
}
