using Noel.Core;
using NUnit.Framework;

/// <summary>Every edit mode test reads the Turkish texts and numbers, whatever language the player chose.</summary>
[SetUpFixture]
public sealed class TestLanguage
{
    private Language _language;

    [OneTimeSetUp]
    public void UseTurkish()
    {
        _language = Localization.Current;
        Localization.Current = Language.Turkish;
    }

    [OneTimeTearDown]
    public void GiveBack() => Localization.Current = _language;
}
