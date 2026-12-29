type: fix

Reading a record without a header whose collection member holds collections that re-read the same member (`List<List<T>>`, `T[][]`, `IEnumerable<IList<T>>`, `Dictionary<string, Dictionary<string, T>>`) now fails the record as a conversion error instead of overflowing the stack, which ended the process.
