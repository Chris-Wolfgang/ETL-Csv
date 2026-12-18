type: fix

Checkpoint writes and the path-based loader builder replace the destination without a check-then-move window, so two writers creating the same new file no longer make a valid write fail with `IOException` on net462 / netstandard hosts; net5.0-net7.0 now use the atomic overwrite move too.
