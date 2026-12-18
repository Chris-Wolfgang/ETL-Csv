type: fix

Cached class maps are now fully initialised before they are shared, so the first parallel runs for a record type no longer race to mutate the same map.
