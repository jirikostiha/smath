---
name: smath
description: "SMath rules: namespaces, FromX and Eval naming, variants, generic math, guards. Always in force in this repository."
load: always
applyTo: "**"
---

# SMath Rules

## SMA-01 · Namespaces are areas of mathematics

A type lives in the namespace of its area of mathematics, and its file in the folder of the same path, such as
`SMath.Geometry2D`, `SMath.Functions1` or `SMath.Statistics`. The root `SMath` holds what every area uses, such
as `Factorial` and `Summation`.

## SMA-02 · Geometry nests under its shape and is named by its input

A geometric formula is a static class nested under the shape and the part of it the formula is about, and the
method is named `FromX` after the quantity X it computes from: `Circle.Region.Area.FromRadius(r)`.

## SMA-03 · Functions and statistics are evaluated by Eval

- A function, a statistic or a count is evaluated by `Eval`, its derivative by `DerivativeEval`:
  `Sine.Eval(x)`, `ArithmeticMean.Eval(values)`, `BinomialCoefficient.Eval(n, k)`.
- A function of one variable is a class with static members only that implements `IMathFunction`, and
  `ISingleDomain` and `ISingleImage` where they apply. It describes itself: parity, continuity, domain,
  image and `PlainTextFormula`.

## SMA-04 · Variants and names

- A variant is a nested class named by an adjective: `Variance.Sample`, `PearsonCorrelation.Weighted`.
- A function, shape or quantity that mathematics knows under an established name keeps it, singular, in the
  English term of its Wikipedia article: `GaussianFunction`, `Stumpff2`, `Hyperbola`.

## SMA-05 · Types and generic math

Formulas live in static classes, generic over the number type with the weakest constraint the formula needs
(`INumberBase<N>`, `IRootFunctions<N>`, `IFloatingPointIeee754<N>` and similar); a `readonly struct` only
holds a small value a caller passes in, such as a grid predicate or a cost map.

## SMA-06 · Guards and documentation

- A method guards its arguments where the mathematics is undefined (a negative factorial) and where a collection
  is null or empty. A closed-form formula on floating-point numbers lets IEEE 754 carry NaN and infinity instead.
- A type's `<remarks>` link the Wikipedia article of the concept.
