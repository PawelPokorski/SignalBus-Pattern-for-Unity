# Contributing & Feedback

This repository is a learning-oriented exploration of **SignalBus vs. Observer Pattern** performance and architecture in Unity.

> **Important note:** The SignalBus implementation itself is already carefully designed to be minimal, allocation-free, and predictable.  
> Feedback is **not expected to change the design of the pattern**. Instead, your help is valuable for verifying benchmarks, example usage, explanations, and interpretation of results.

It's **not an authoritative source** and may contain:
- incorrect assumptions,
- incomplete explanations,
- misinterpretations of patterns,
- benchmarking mistakes or inaccuracies,
- Unity-specific edge cases that were overlooked.

Because of this, **your feedback is extremely valuable**.

## How you can help

### 1. Test the code

Try the included examples in different environments:
- PC (Intel / AMD)
- mobile devices (ARM -- Android / iOS)
- IL2CPP / Mono
- Development vs Release builds
- Unity editor vs standalone

Performance can differ between platforms — especially between x64 and ARM — so any test results you share help make the comparison more accurate.

### 2. Report bugs

If you find any issue, whether big or small, please open an issue:
- incorrect behaviour in the example code
- GC spikes
- missing cleanup
- event propagation problems
- unexpected allocations

### 3. Correct or refine explanations

If you notice:
- misleading descriptions,
- unclear logic around how the patterns work
- terminology that could be improved
- poor reasoning or incorrect conclusions

please let me know. This project aims to help others, so correctness matters.

### 4. Verify benchmarks

Benchmarking is extremely sensitive to setup. If you see:
- suspicious number
- inconsistencies
- different results on your hardware

feel free to submit your findings. They can help refine the analysis.

## Why this matters

I am **not a professional systems engineer** -- I am exploring, learning, and documenting as I go.\
Mistakes are possible.

Community feedback ensures this repository becomes:
- more accurate
- more useful
- more technically solid
- and more beginner-friendly

Thank you to everyone who takes a moment to test, review, or improve any part of this project!

If you want to propose improvements directly, feel free to open a PR or issue anytime.