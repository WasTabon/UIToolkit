using System;

namespace UITweenKit
{
    [Flags]
    public enum Edges
    {
        None = 0,
        Left = 1,
        Right = 2,
        Top = 4,
        Bottom = 8,
        Horizontal = Left | Right,
        Vertical = Top | Bottom,
        All = Left | Right | Top | Bottom
    }

    [Flags]
    public enum Corners
    {
        None = 0,
        TopLeft = 1,
        TopRight = 2,
        BottomLeft = 4,
        BottomRight = 8,
        Top = TopLeft | TopRight,
        Bottom = BottomLeft | BottomRight,
        Left = TopLeft | BottomLeft,
        Right = TopRight | BottomRight,
        All = TopLeft | TopRight | BottomLeft | BottomRight
    }
}
