type: internal

Re-baseline the shadow allocation gate from a Linux run of `develop` (3f62b22, run 53205024168): `bursty_small` drops from 273.1 MB to 142.9 MB, so its +50% gate catches a doubling again; the other three scenarios absorb the library-owned binder's 11-19% increase (#1000).
