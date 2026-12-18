type: fix

A `BadDataFound` callback that throws now aborts extraction with the caller's own exception, unwrapped and not routed to `ErrorPolicy`; before, a `Skip` policy swallowed it and dropped the rest of the file.
