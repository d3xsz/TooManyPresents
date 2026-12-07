using Noel.Core;
using Noel.Gameplay;

namespace Noel.Presentation
{
    /// <summary>Puts the wishes of the elves into words.</summary>
    internal static class RequestText
    {
        public static string Describe(TextTable texts, in Request request) => string.Format(
            texts.Get(request.Definition.TextKey), NumberFormatter.Short(request.Amount),
            request.Toy != null ? texts.Get(request.Toy.NameKey) : string.Empty);

        public static string Progress(TextTable texts, in Request request) => string.Format(
            texts.Get("request.progress"), NumberFormatter.Short(request.Progress), NumberFormatter.Short(request.Amount));

        public static string Reward(TextTable texts, in Request request) => request.Keys > 0
            ? string.Format(texts.Get("request.keys"), request.Keys)
            : string.Format(texts.Get("request.joy"), NumberFormatter.Short(request.Joy));
    }
}
