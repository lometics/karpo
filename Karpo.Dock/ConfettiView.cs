// §801: one burst of confetti over a panel as Karpo Pro turns on (Karpo.Core\Confetti.cs says where every piece is): a small
// sprite a piece over the panel's drawing, moved by the compositor alone — no timer a frame, nothing painted —, cut to the
// panel, taking no pointer. Whoever shows it lets it go once it is over (EditDeck's timer).

using System.Numerics;
using System.Runtime.InteropServices;
using Karpo.Core;
using Windows.UI;
using Windows.UI.Composition;

namespace Karpo.Dock;

internal sealed class ConfettiView : IDisposable
{
    private readonly ContainerVisual holder;
    private readonly List<IDisposable> made = [];
    private readonly List<(SpriteVisual Sprite, ConfettiPiece Piece)> pieces = [];
    private readonly float scale;

    /// <param name="size">The panel's size, px at <paramref name="scale"/>.</param>
    public ConfettiView(Compositor c, Vector2 size, float scale, int seed = 23)
    {
        this.scale = scale;
        holder = Keep(c.CreateContainerVisual());
        holder.Size = size;
        holder.Clip = Keep(c.CreateInsetClip());
        var inks = Confetti.Colours.Select(ink => Keep(c.CreateColorBrush(Color.FromArgb(ink.A, ink.R, ink.G, ink.B)))).ToList();
        foreach (var piece in Confetti.Burst(seed, size.X / scale, size.Y / scale))
        {
            var sprite = Keep(c.CreateSpriteVisual());
            sprite.Size = new Vector2((float)piece.Width, (float)piece.Height) * scale;
            sprite.AnchorPoint = new Vector2(0.5f, 0.5f);
            sprite.Brush = inks[piece.Hue];
            sprite.Opacity = 0;
            holder.Children.InsertAtTop(sprite);
            pieces.Add((sprite, piece));
        }
    }

    /// <summary>Tests only: how many pieces it has.</summary>
    internal int Count => pieces.Count;

    /// <summary>On top of everything in <paramref name="into"/>, the panel's content: again wherever something was put there since.</summary>
    public void Over(ContainerVisual into)
    {
        try
        {
            holder.Parent?.Children.Remove(holder);
        }
        catch (Exception error) when (error is ObjectDisposedException or COMException)
        {
            // The showing it stood in was let go of: its tree with it.
        }
        into.Children.InsertAtTop(holder);
    }

    /// <summary>The burst thrown, once.</summary>
    public void Throw()
    {
        var c = holder.Compositor;
        var straight = Keep(MotionEase.Straight(c));
        foreach (var (sprite, piece) in pieces)
        {
            using var offset = c.CreateVector3KeyFrameAnimation();
            using var turn = c.CreateScalarKeyFrameAnimation();
            using var seen = c.CreateVector3KeyFrameAnimation();
            using var opacity = c.CreateScalarKeyFrameAnimation();
            for (var step = 0; step <= Confetti.Steps; step++)
            {
                var at = step / (float)Confetti.Steps;
                var pose = Confetti.At(piece, Confetti.DurationMs * step / Confetti.Steps);
                offset.InsertKeyFrame(at, Place(pose), straight);
                turn.InsertKeyFrame(at, (float)pose.Degrees, straight);
                seen.InsertKeyFrame(at, new Vector3(1, (float)pose.Seen, 1), straight);
                opacity.InsertKeyFrame(at, (float)pose.Opacity, straight);
            }
            foreach (var moved in new KeyFrameAnimation[] { offset, turn, seen, opacity })
            {
                moved.Duration = Motion.Lap(Confetti.DurationMs);
            }
            sprite.StartAnimation("Offset", offset);
            sprite.StartAnimation("RotationAngleInDegrees", turn);
            sprite.StartAnimation("Scale", seen);
            sprite.StartAnimation("Opacity", opacity);
        }
    }

    /// <summary>Pictures only: every piece where it is <paramref name="ms"/> into the burst, standing.</summary>
    internal void Pose(double ms)
    {
        foreach (var (sprite, piece) in pieces)
        {
            var pose = Confetti.At(piece, ms);
            foreach (var moved in new[] { "Offset", "RotationAngleInDegrees", "Scale", "Opacity" })
            {
                sprite.StopAnimation(moved);
            }
            sprite.Offset = Place(pose);
            sprite.RotationAngleInDegrees = (float)pose.Degrees;
            sprite.Scale = new Vector3(1, (float)pose.Seen, 1);
            sprite.Opacity = (float)pose.Opacity;
        }
    }

    private Vector3 Place(ConfettiPose pose) => new((float)pose.X * scale, (float)pose.Y * scale, 0);

    public void Dispose()
    {
        try
        {
            holder.Parent?.Children.Remove(holder);
        }
        catch (Exception error) when (error is ObjectDisposedException or COMException)
        {
            // The showing it stood in was let go of: its tree with it.
        }
        for (var at = made.Count - 1; at >= 0; at--)
        {
            made[at].Dispose();
        }
        made.Clear();
        pieces.Clear();
    }

    private T Keep<T>(T value)
        where T : IDisposable
    {
        made.Add(value);
        return value;
    }
}
