namespace Atc.Wpf.Tests.Controls.Media.W3cSvg;

public sealed class SvgRenderTests
{
    private const string SvgOpen = """<svg viewBox="0 0 10 10" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">""";

    [StaTheory]
    [InlineData("rgb(255,0,0)", 255, 255, 0, 0)]
    [InlineData("rgb(10, 10, 10)", 255, 10, 10, 10)]
    [InlineData("rgb(100%, 0%, 0%)", 255, 255, 0, 0)]
    [InlineData("rgba(0,0,255,1)", 255, 0, 0, 255)]
    [InlineData("rgba(0,0,255,0)", 0, 0, 0, 255)]
    public void RgbFill_IsRenderedAsThatColor(
        string fill,
        byte a,
        byte r,
        byte g,
        byte b)
    {
        var drawing = Render($"""{SvgOpen}<rect width="10" height="10" fill="{fill}" /></svg>""");

        var brush = Assert.IsType<SolidColorBrush>(GeometryDrawings(drawing).Single().Brush);
        Assert.Equal(Color.FromArgb(a, r, g, b), brush.Color);
    }

    [StaFact]
    public void RgbaFill_HalfTransparent_HasHalfAlpha()
    {
        var drawing = Render($"""{SvgOpen}<rect width="10" height="10" fill="rgba(255,0,0,0.5)" /></svg>""");

        var brush = Assert.IsType<SolidColorBrush>(GeometryDrawings(drawing).Single().Brush);
        Assert.InRange(brush.Color.A, 127, 128);
        Assert.Equal((255, 0, 0), (brush.Color.R, brush.Color.G, brush.Color.B));
    }

    [StaFact]
    public void GradientStop_WithoutStopColor_IsBlack()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs>
                <linearGradient id="g"><stop offset="0" /><stop offset="1" stop-color="red" /></linearGradient>
              </defs>
              <rect width="10" height="10" fill="url(#g)" />
            </svg>
            """);

        var brush = Assert.IsType<LinearGradientBrush>(GeometryDrawings(drawing).Single().Brush);
        Assert.Equal(2, brush.GradientStops.Count);
        Assert.Equal(Colors.Black, brush.GradientStops[0].Color);
        Assert.Equal(Colors.Red, brush.GradientStops[1].Color);
    }

    [StaFact]
    public void GradientStop_WithInvalidStopColor_IsBlack()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs>
                <linearGradient id="g"><stop offset="0" stop-color="#12" /><stop offset="1" stop-color="red" /></linearGradient>
              </defs>
              <rect width="10" height="10" fill="url(#g)" />
            </svg>
            """);

        var brush = Assert.IsType<LinearGradientBrush>(GeometryDrawings(drawing).Single().Brush);
        Assert.Equal(Colors.Black, brush.GradientStops[0].Color);
    }

    [StaFact]
    public void SameFillColor_DifferentFillOpacity_EachShapeGetsItsOwnOpacity()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <rect width="5" height="10" fill="red" fill-opacity="0.2" />
              <rect x="5" width="5" height="10" fill="red" />
              <rect x="5" width="5" height="10" fill="red" fill-opacity="0.2" />
            </svg>
            """);

        var alphas = GeometryDrawings(drawing)
            .Select(x => ((SolidColorBrush)x.Brush).Color.A)
            .ToArray();
        Assert.Equal(new byte[] { 51, 255, 51 }, alphas);
    }

    [StaTheory]
    [InlineData("", 0)]
    [InlineData("indefinite", 0)]
    [InlineData("0:00:05", 0)]
    [InlineData("500ms", 500)]
    [InlineData("2s", 2000)]
    [InlineData("2", 2000)]
    public void AnimateDuration_IsParsedOrFallsBackToZero(
        string dur,
        int expectedMilliseconds)
    {
        var durAttribute = string.IsNullOrEmpty(dur)
            ? string.Empty
            : $"""dur="{dur}" """;
        var svgRender = new SvgRender();

        svgRender.LoadXmlDrawing(
            $$"""
            {{SvgOpen}}
              <g>
                <circle id="c" cx="5" cy="5" r="2" />
                <animate xlink:href="#c" attributeName="r" values="2;4;2" {{durAttribute}}repeatCount="indefinite" />
              </g>
            </svg>
            """);

        var group = Assert.IsType<Group>(svgRender.Svg!.Elements.Single());
        var animate = Assert.Single(group.Elements.OfType<Animate>());
        Assert.Equal(TimeSpan.FromMilliseconds(expectedMilliseconds), animate.Duration);
    }

    [StaTheory]
    [InlineData("0 0 24 24")]
    [InlineData("0,0,24,24")]
    [InlineData("0, 0, 24, 24")]
    [InlineData("0 0  24 24")]
    [InlineData("0\t0\n24\r\n24")]
    public void ViewBox_SeparatedByWhitespaceOrComma_IsParsed(string viewBox)
    {
        var svgRender = new SvgRender();

        svgRender.LoadXmlDrawing($"""<svg viewBox="{viewBox}" xmlns="http://www.w3.org/2000/svg"><rect width="10" height="10" /></svg>""");

        Assert.Equal(new Rect(0, 0, 24, 24), svgRender.Svg!.ViewBox);
    }

    [StaTheory]
    [InlineData("0 0 24")]
    [InlineData("0 0 24 24 1")]
    [InlineData("a b c d")]
    public void ViewBox_NotFourNumbers_IsIgnored(string viewBox)
    {
        var svgRender = new SvgRender();

        svgRender.LoadXmlDrawing($"""<svg viewBox="{viewBox}" xmlns="http://www.w3.org/2000/svg"><rect width="10" height="10" /></svg>""");

        Assert.Null(svgRender.Svg!.ViewBox);
    }

    [StaTheory]
    [InlineData("""<g id="a"><rect width="1" height="1" /><use href="#a" /></g>""")]
    [InlineData("""<use id="u" href="#u" />""")]
    [InlineData("""<g id="a"><use href="#b" /></g><g id="b"><use href="#a" /></g>""")]
    public void Use_ReferencingItselfOrAnAncestor_DoesNotRecurseForever(
        string body)
    {
        var drawing = Render($"{SvgOpen}{body}</svg>");

        Assert.NotNull(drawing);
    }

    [StaFact]
    public void Use_SameTargetTwice_RendersBoth()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs><rect id="r" width="2" height="2" fill="red" /></defs>
              <use href="#r" x="0" y="0" />
              <use href="#r" x="5" y="5" />
            </svg>
            """);

        Assert.Equal(2, GeometryDrawings(drawing).Count());
    }

    [StaFact]
    public void ClipPathRectangle_UsesXAndY()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs><clipPath id="c"><rect x="2" y="3" width="4" height="5" rx="1" ry="1" /></clipPath></defs>
              <rect width="10" height="10" clip-path="url(#c)" />
            </svg>
            """);

        var clipped = DrawingGroups(drawing).Single(x => x.ClipGeometry is RectangleGeometry);
        var clip = (RectangleGeometry)clipped.ClipGeometry;
        Assert.Equal(new Rect(2, 3, 4, 5), clip.Rect);
        Assert.Equal(1d, clip.RadiusX);
        Assert.Equal(1d, clip.RadiusY);
    }

    [StaFact]
    public void ClipPath_WithoutChildren_ClipsToNothing()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs><clipPath id="c" /></defs>
              <rect width="10" height="10" clip-path="url(#c)" />
            </svg>
            """);

        var clipped = DrawingGroups(drawing).Single(x => x.ClipGeometry is not null);
        Assert.True(clipped.ClipGeometry.IsEmpty());
    }

    [StaTheory]
    [InlineData("polygon")]
    [InlineData("polyline")]
    public void PolyShape_WithoutPoints_IsSkipped(string element)
    {
        var drawing = Render($"""{SvgOpen}<{element} points="" /><{element} /><rect width="1" height="1" /></svg>""");

        Assert.Single(GeometryDrawings(drawing));
    }

    [StaFact]
    public void RadialGradient_FocalPoint_IsNotScaled()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs><radialGradient id="g" fx="0.3" fy="0.7"><stop offset="0" stop-color="red" /><stop offset="1" stop-color="blue" /></radialGradient></defs>
              <rect width="10" height="10" fill="url(#g)" />
            </svg>
            """);

        var brush = Assert.IsType<RadialGradientBrush>(GeometryDrawings(drawing).Single().Brush);
        Assert.Equal(new Point(0.3, 0.7), brush.GradientOrigin);
        Assert.Equal(new Point(0.5, 0.5), brush.Center);
    }

    [StaFact]
    public void RadialGradient_DefaultFocalPoint_IsTheCenter()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <defs><radialGradient id="g" cx="0.4" cy="0.6"><stop offset="0" stop-color="red" /><stop offset="1" stop-color="blue" /></radialGradient></defs>
              <rect width="10" height="10" fill="url(#g)" />
            </svg>
            """);

        var brush = Assert.IsType<RadialGradientBrush>(GeometryDrawings(drawing).Single().Brush);
        Assert.Equal(new Point(0.4, 0.6), brush.GradientOrigin);
        Assert.Equal(new Point(0.4, 0.6), brush.Center);
    }

    [StaFact]
    public void OverrideStrokeWidth_ClearedBetweenRenders_RestoresTheSvgStrokeWidth()
    {
        var svgRender = new SvgRender { OverrideStrokeWidth = 5 };
        var overridden = svgRender.LoadXmlDrawing($"""{SvgOpen}<line x1="0" y1="0" x2="10" y2="10" stroke="red" stroke-width="2" /></svg>""");
        Assert.Equal(5d, GeometryDrawings(overridden).Single().Pen.Thickness);

        svgRender.OverrideStrokeWidth = null;
        var restored = svgRender.CreateDrawing(svgRender.Svg!);

        Assert.Equal(2d, GeometryDrawings(restored).Single().Pen.Thickness);
    }

    [StaFact]
    public void Path_WithInvalidData_IsSkippedAndTheOtherShapesRender()
    {
        var drawing = Render(
            $$"""
            {{SvgOpen}}
              <rect width="2" height="2" fill="red" />
              <path d="M 0 0 L x y Q" fill="blue" />
              <rect x="5" width="2" height="2" fill="green" />
            </svg>
            """);

        Assert.Equal(2, GeometryDrawings(drawing).Count());
    }

    [StaFact]
    public void Animate_WithInvalidValues_IsSkippedAndTheOtherShapesRender()
    {
        var svgRender = new SvgRender { UseAnimations = true };

        var drawing = svgRender.LoadXmlDrawing(
            $$"""
            {{SvgOpen}}
              <g>
                <circle id="c" cx="5" cy="5" r="2" />
                <animate xlink:href="#c" attributeName="r" values="2;oops;2" dur="1s" />
              </g>
              <rect width="2" height="2" />
            </svg>
            """);

        Assert.Equal(2, GeometryDrawings(drawing).Count());
    }

    [StaTheory]
    [InlineData("0.5 1.5", 1d, new[] { 0.5, 1.5 })]
    [InlineData("0.5,1.5", 2d, new[] { 0.25, 0.75 })]
    [InlineData("3 1", 1d, new[] { 3d, 1d })]
    public void StrokeDashArray_FractionalValues_AreKept(
        string dashArray,
        double strokeWidth,
        double[] expectedDashes)
    {
        var drawing = Render(
            $"""{SvgOpen}<line x1="0" y1="0" x2="10" y2="0" stroke="red" stroke-width="{strokeWidth.ToString(CultureInfo.InvariantCulture)}" stroke-dasharray="{dashArray}" /></svg>""");

        var dashes = GeometryDrawings(drawing).Single().Pen.DashStyle.Dashes;
        Assert.Equal(expectedDashes, dashes.ToArray());
    }

    private static DrawingGroup Render(string svg)
        => new SvgRender().LoadXmlDrawing(svg);

    private static IEnumerable<GeometryDrawing> GeometryDrawings(
        DrawingGroup group)
    {
        foreach (var child in group.Children)
        {
            switch (child)
            {
                case GeometryDrawing geometryDrawing:
                    yield return geometryDrawing;
                    break;
                case DrawingGroup childGroup:
                    foreach (var nested in GeometryDrawings(childGroup))
                    {
                        yield return nested;
                    }

                    break;
            }
        }
    }

    private static IEnumerable<DrawingGroup> DrawingGroups(DrawingGroup group)
    {
        foreach (var child in group.Children.OfType<DrawingGroup>())
        {
            yield return child;

            foreach (var nested in DrawingGroups(child))
            {
                yield return nested;
            }
        }
    }
}