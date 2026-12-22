type: internal

Releases are now cut by pushing a `v*` tag: `release.yaml` attaches every asset to a draft release, then publishes it, so the repository can turn on immutable releases. A release published directly from the GitHub UI is refused.
