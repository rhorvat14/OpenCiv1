# Important changes introduced in OpenCiv1

<ul>
<li>The go to code has been upgraded.</li>
<li>The map generation code doesn't correct X shapes anymore.</li>
<li>The <a href="https://en.wikipedia.org/wiki/Euclidean_distance">Euclidean distance</a>
has been replaced with <a href="https://en.wikipedia.org/wiki/Chebyshev_distance">Chebyshev distance</a> calculation.</li>
</ul>

## Why did you change the Euclidean distance calculation to Chebyshev distance?

As the name "One More Turn" suggests, the game is based on turns. Therefore, distance calculations should be based on moves (or turns), not Euclidean distance (the right-angled triangle and hypotenuse calculation).

Euclidean distance favors 45-degree distances, calculating more moves than are actually required.

The following two simple diagrams illustrate the difference.

<img src="src/Resources/Images/Chebyshev.png" alt="Chebyshev" width="300" />
<img src="src/Resources/Images/Euclidean.png" alt="Euclidean" width="300" />

Legend:<br/>
Chebyshev distance<br/>
(Euclidean distance, Integer Euclidean distance)

### Formulas

<ul>
<li>Euclidean distance (Pythagorean distance): D = Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1))</li>
<li>Integer Euclidean distance (what Sid Meier used instead of floating-point arithmetic): D = Min(Abs(x2 - x1), Abs(y2 - y1)) / 2 + Max(Abs(x2 - x1), Abs(y2 - y1)) <b>Note: Assume that all calculations use integer arithmetic, with no decimals.</b></li>
<li>Chebyshev distance: D = Max(Abs(x2 - x1), Abs(y2 - y1))</li>
</ul>

### Description

Euclidean distance (Yellow) calculates more moves than necessary, while Chebyshev distance (Blue) gives the exact number of moves required to move from coordinates x1, y1 to coordinates x2, y2.

Suppose you have two cities located at coordinates (40, 20) and (50, 20). The distance between these two cities is exactly 10 moves. Therefore, you earn trade points based on that distance, and the algorithm calculates the nearest city using this assumption.

Now suppose you have two cities located at coordinates (40, 20) and (50, 30). The number of moves between these two cities is also 10. However, the Euclidean distance calculation gives us approximately 14.14 moves (or 15 when rounded up).

### Conclusion

The only aspect of the game affected by this change in the distance calculation is trade route income.
