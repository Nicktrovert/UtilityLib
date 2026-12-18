# TODO

Features to be implemented.

## General

Todo's regarding the general codebase

- [ ] Restructure Data Structures and Data Types into individual namespaces
- [ ] Refactor Tests into only `UtilityLib.Tests` and mirror `UtilityLib` folder structure

## Data Structures

Data structures that could be added for the [`UData`](./UtilityLib/UData) namespace.

- [ ] `UStack<T>` | LIFO collection
- [ ] `UQueue<T>` | FIFO collection
- [ ] `UDeque<T>` | Double-ended queue
- [ ] `URingBuffer<T>` | Fixed-size circular buffer
- [ ] `UBinarySearchTree<T>` | Ordered binary tree
- [ ] `UHeap<T>` | Min-heap and max-heap
- [ ] `UGraph<T>` | Directed and undirected graphs
- [ ] `UBiDictionary<TKey, TValue>` | Bidirectional dictionary
- [ ] `UTrie<T>` | Prefix tree, useful for autocomplete
- [ ] `ULRUCache<TKey, TValue>` | Least recently used cache
- [ ] `UAVLTree<T>` | Self-balancing binary search tree
- [ ] `UQuadTree<T>` | Spatial partitioning in two dimensions
- [ ] `USparseMatrix<T>` | Memory-efficient sparse matrix

## Data Types

Data types that could be added for the [`UData`](./UtilityLib/UData) namespace.

- [ ] `UAngle` | Degrees, radians, turns
- [ ] `UMass` | Grams, kilograms, pounds
- [ ] `USpeed` | km/h, mph, m/s
- [ ] `UDataSize` | Bytes, MB, MiB, GB, GiB
- [ ] `UColor` | RGB, RGBA, HSL, HSV, HEX
- [ ] `UFraction` | Exact fractional arithmetic
- [ ] `UComplex` | Complex numbers
- [ ] `UMatrix` | Matrix arithmetic and transformations
- [ ] `URange<T>` | Generic intervals and range operations
- [ ] `USemanticVersion` | Version parsing and comparison
- [ ] `UPercentage` | Percentage arithmetic
- [ ] `UBitField` | Manipulation of individual bits
- [ ] `UQuaternion` | Three-dimensional rotations
- [ ] `UOptional<T>` | Explicit representation of optional values
- [ ] `UResult<T, TError>` | Rust-style error handling
  - [x] Core Implementation
    - [x] create class
    - [x] define fields
    - [x] construction logic
    - [x] `Ok()` and `Fail()`
    - [x] `IsSuccess` and `IsFailure`
    - [x] `Value` and `Error`
    - [x] Test state invariants
  - [ ] Value access
    - [x] `TryGetValue()`
    - [x] `TryGetError()`
    - [x] `Unwrap()`
    - [x] `UnwrapOr()`
    - [x] `UnwrapOrElse()`
    - [x] nullable reference annotations
    - [ ] Write access related tests
  - [ ] Functional API
    - [x] `Map()`
    - [x] `MapError()`
    - [x] `Bind()`
    - [x] `Match<TResult>()`
    - [x] `Match()` action overload
    - [ ] Test chained operations and lazy delegate execution
  - [ ] Extended functionality
    - [ ] `Tap()` and `TapError()`
    - [ ] `Recover()`
    - [ ] `OrElse()`
    - [ ] `Ensure()`
    - [ ] `UUnit` data type for `void` returns
    - [x] value based equality comparison `IEquatable<UResult<T, TError>>`
      - [x] `Equals(UResult<...> other)`
      - [x] `Equals(object? obj)`
      - [x] `GetHashCode()`
      - [x] `operator ==()`
      - [x] `operator !=()`
  - [ ] Finalization
    - [ ] XML documentation
    - [ ] Markdown documentation
    - [ ] practical usage examples
    - [ ] review nullability warnings
    - [ ] run all unit tests

## Mathematical

Utilities for [`UtilityMath`](./UtilityLib/UtilityMath.cs).

- [ ] `Gcd(a, b)` | Greatest common divisor
- [ ] `Lcm(a, b)` | Least common multiple
- [ ] `Factorial(n)` | Factorial
- [ ] `Binomial(n, k)` | Binomial coefficient
- [ ] `PrimeFactors(n)` | Prime factorization
- [ ] `ModPow(a, b, m)` | Modular exponentiation
- [ ] `ModInverse(a, m)` | Modular multiplicative inverse
- [ ] `Lerp(a, b, t)` | Linear interpolation
- [ ] `InverseLerp(a, b, x)` | Inverse interpolation
- [ ] `Map(x, a, b, c, d)` | Map between numerical ranges
- [ ] `Normalize(x, min, max)` | Normalize to a range of 0-1
- [ ] `Wrap(x, min, max)` | Wrap values around boundaries
- [ ] `UStatistics` class
  - [ ] mean
  - [ ] median
  - [ ] mode
  - [ ] variance
  - [ ] standard deviation
  - [ ] covariance
  - [ ] correlation

## String and collection extensions

Extensions for String and collections.

- [ ] `ToSnakeCase()` | `hello_world`
- [ ] `ToCamelCase()` | `helloWorld`
- [ ] `ToPascalCase()` | `HelloWorld`
- [ ] `ToKebabCase()` | `hello-world`
- [ ] `IsPalindrome()` | `"racecar"` → `true`
- [ ] `Truncate(5)` | `"Hello world"` → `"Hello"`
- [ ] `LevenshteinDistance(other)` | Calculate edit distance
- [ ] `RemoveWhitespace()` | `"a b c"` → `"abc"`
- [ ] `Shuffle()` | Randomize a collection
- [ ] `RandomElement()` | Select a random element
- [ ] `WeightedRandom()` | Weighted random selection
- [ ] `Frequency()` | Count occurences of elements
- [ ] `Permutations()` | Generate all permutations
- [ ] `Combinations(k)` | Generate all combinations

## New Modules

New Modules to be added.

- [ ] `UConfig` | Configuration management. Read and write `.env` INI and JSON files, provide default values and typed access.
- [ ] `UConsole` | Terminal utilities. Colored output, tables, progress bars, interactive menus, spinners and argument parsing.
- [ ] `UBenchmark` | Performance measurement. Measure execution time, allocations and compare algorithm performance.
- [ ] `UHistory<T>` | Undo and redo. Generic state history for editors, GUI applications and games.
- [ ] `UThreading` | Concurrency utilities. Implement reusable object pools, task queues, debouncing, throttling and asynchronous retry policies.
- [ ] `UMusic` | Music theory utilities. Represent notes, intervals, scales, chords and frequencies. Maybe also transposition, MIDI conversion, chord inversion and equal-temperament tuning.

## Algorithm Modules

More Ambitious Modules that have to do with algorithms.

- [ ] `USearch` | Binary, linear, interpolation search
- [ ] `UPathfinding` | Dijkstra, A*, BFS, Floyd-Warshall
- [ ] `UCompression` | Huffman coding, RLE, LZW
- [ ] `UHashing` | CRC32, FNV.1a, non-cryptographic hashing
- [ ] `UText` | Levenshtein, KMP, Rabin-Karp
- [ ] `UNoise` | Perlin noise, Simplex noise, value noise
- [ ] `UGeometry` | Intersections, convex hull, collision detection
- [ ] `UCombinatorics` | Permutations, combinations, Cartesian products
