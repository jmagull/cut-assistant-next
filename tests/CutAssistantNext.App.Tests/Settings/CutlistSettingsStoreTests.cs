using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Tests.Settings;

public sealed class CutlistSettingsStoreTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void Build79A6IndependentLoadPreferencesSurviveReopening(bool directSize, bool autoRate)
    {
        var directory = Directory.CreateTempSubdirectory("can-a6-settings-");
        try
        {
            var path = Path.Combine(directory.FullName, "cutlist-settings.json");
            var size = directSize ? CutlistFileSizeLoadPreference.LoadDirectly : CutlistFileSizeLoadPreference.Ask;
            var rate = autoRate ? CutlistFrameRateLoadPreference.ConvertAndLoad : CutlistFrameRateLoadPreference.Ask;
            new CutlistSettingsStore(path).Save(new CutlistSettings
            {
                DefaultAuthor = "Jörg", QuickTexts = ["Grüße"],
                PublishedBatchStorage = BatchPublishedStoragePreference.EnqueueDirectly,
                FileSizeLoad = size, FrameRateLoad = rate
            });
            var loaded = Assert.IsType<CutlistSettings>(new CutlistSettingsStore(path).Load());
            Assert.Equal(size, loaded.FileSizeLoad);
            Assert.Equal(rate, loaded.FrameRateLoad);
            Assert.Equal("Jörg", loaded.DefaultAuthor);
            Assert.Equal(BatchPublishedStoragePreference.EnqueueDirectly, loaded.PublishedBatchStorage);
            using var json = System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal(size.ToString(), json.RootElement.GetProperty("FileSizeLoad").GetString());
            Assert.Equal(rate.ToString(), json.RootElement.GetProperty("FrameRateLoad").GetString());
        }
        finally { directory.Delete(recursive: true); }
    }

    [Theory]
    [InlineData("\"unknown\"")]
    [InlineData("1")]
    [InlineData("\"1\"")]
    [InlineData("null")]
    [InlineData("true")]
    [InlineData("[]")]
    [InlineData("{}")]
    public void Build79A6InvalidOptionalValuesDoNotLoseIndependentValidSettings(string invalid)
    {
        var directory = Directory.CreateTempSubdirectory("can-a6-invalid-");
        try
        {
            var path = Path.Combine(directory.FullName, "cutlist-settings.json");
            var store = new CutlistSettingsStore(path);
            File.WriteAllText(path, $$"""{"DefaultAuthor":"Jörg","FileSizeLoad":{{invalid}},"FrameRateLoad":"ConvertAndLoad"}""");
            var loaded = Assert.IsType<CutlistSettings>(store.Load());
            Assert.Equal(CutlistFileSizeLoadPreference.Ask, loaded.FileSizeLoad);
            Assert.Equal(CutlistFrameRateLoadPreference.ConvertAndLoad, loaded.FrameRateLoad);
            Assert.Equal("Jörg", loaded.DefaultAuthor);
            File.WriteAllText(path, $$"""{"DefaultAuthor":"Jörg","FileSizeLoad":"LoadDirectly","FrameRateLoad":{{invalid}}}""");
            loaded = Assert.IsType<CutlistSettings>(store.Load());
            Assert.Equal(CutlistFileSizeLoadPreference.LoadDirectly, loaded.FileSizeLoad);
            Assert.Equal(CutlistFrameRateLoadPreference.Ask, loaded.FrameRateLoad);
            Assert.Equal("Jörg", loaded.DefaultAuthor);
        }
        finally { directory.Delete(recursive: true); }
    }

    [Fact]
    public void Build79A6NewAndLegacySettingsAskByDefault()
    {
        var defaults = CutlistSettings.CreateDefault();
        Assert.Equal(CutlistFileSizeLoadPreference.Ask, defaults.FileSizeLoad);
        Assert.Equal(CutlistFrameRateLoadPreference.Ask, defaults.FrameRateLoad);
        var directory = Directory.CreateTempSubdirectory("can-a6-legacy-");
        try
        {
            var path = Path.Combine(directory.FullName, "cutlist-settings.json");
            File.WriteAllText(path, """{"DefaultAuthor":"Jörg","PublishedBatchStorage":"EnqueueDirectly"}""");
            var loaded = Assert.IsType<CutlistSettings>(new CutlistSettingsStore(path).Load());
            Assert.Equal(CutlistFileSizeLoadPreference.Ask, loaded.FileSizeLoad);
            Assert.Equal(CutlistFrameRateLoadPreference.Ask, loaded.FrameRateLoad);
            Assert.Equal(BatchPublishedStoragePreference.EnqueueDirectly, loaded.PublishedBatchStorage);
        }
        finally { directory.Delete(recursive: true); }
    }
    [Fact]
    public void SaveAndLoad_PreservesSettings()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        try
        {
            var store = new CutlistSettingsStore(settingsPath);

            var settings = new CutlistSettings
            {

                QuickTexts =
                [
                    "Mit Cut Assistant Next geschnitten.",
                    "Werbung vollständig entfernt."
                ]
            };

            store.Save(settings);

            var loaded = store.Load();

            Assert.NotNull(loaded);

            Assert.Equal(
                settings.QuickTexts,
                loaded.QuickTexts);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(
                    tempDirectory,
                    recursive: true);
            }
        }
    }

    [Fact]
    public void CreateDefault_ReturnsFiveSuggestedQuickTexts()
    {
        var settings =
            CutlistSettings.CreateDefault();

        Assert.Equal(
            [
                "Keine Werbung gefunden.",
                "Werbung vollständig entfernt.",
                "Unter Verwendung von MP4Box aus dem GPAC Paket geschnitten.",
                "Teil 1 von 2",
                "Teil 2 von 2"
            ],
            settings.QuickTexts);
        Assert.Equal(CutlistSettings.OtrCanQuickText, settings.QuickText6);
        Assert.Equal(6, settings.GetQuickTexts().Count);
        Assert.Equal(BatchPublishedStoragePreference.Ask, settings.PublishedBatchStorage);
    }

    [Fact]
    public void Load_WithMissingFile_ReturnsNull()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        var store = new CutlistSettingsStore(
            settingsPath);

        var loaded = store.Load();

        Assert.Null(loaded);
    }

    [Fact]
    public void Load_WithInvalidJson_ReturnsNull()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(tempDirectory);

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        try
        {
            File.WriteAllText(
                settingsPath,
                "{ invalid json");

            var store = new CutlistSettingsStore(
                settingsPath);

            var loaded = store.Load();

            Assert.Null(loaded);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(
                    tempDirectory,
                    recursive: true);
            }
        }
    }

    [Fact]
    public void SaveAndLoad_PreservesUmlautsInQuickTexts()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        try
        {
            var store = new CutlistSettingsStore(
                settingsPath);

            var settings = new CutlistSettings
            {

                QuickTexts =
                [
                    "Werbung vollständig entfernt.",
                    "Übergänge geprüft."
                ]
            };

            store.Save(settings);

            var loaded = store.Load();

            Assert.NotNull(loaded);
            Assert.Equal(
                settings.QuickTexts,
                loaded.QuickTexts);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(
                    tempDirectory,
                    recursive: true);
            }
        }
    }

    [Fact]
    public void Save_WritesUtf8WithoutBom()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        try
        {
            var store = new CutlistSettingsStore(
                settingsPath);

            store.Save(
                CutlistSettings.CreateDefault());

            var bytes = File.ReadAllBytes(
                settingsPath);

            var hasUtf8Bom =
                bytes.Length >= 3 &&
                bytes[0] == 0xEF &&
                bytes[1] == 0xBB &&
                bytes[2] == 0xBF;

            Assert.False(hasUtf8Bom);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(
                    tempDirectory,
                    recursive: true);
            }
        }
    }

    [Fact]
    public void SaveAndLoad_PreservesDefaultAuthor()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        try
        {
            var store = new CutlistSettingsStore(
                settingsPath);

            var settings = new CutlistSettings
            {
                DefaultAuthor = "joerg",

                QuickTexts = []
            };

            store.Save(settings);

            var loaded = store.Load();

            Assert.NotNull(loaded);
            Assert.Equal(
                "joerg",
                loaded.DefaultAuthor);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(
                    tempDirectory,
                    recursive: true);
            }
        }
    }
    [Fact]
    public void Load_WithLegacyNameTemplate_LoadsRemainingSettings()
    {
        var tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "CutAssistantNext.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(
            tempDirectory);

        var settingsPath = Path.Combine(
            tempDirectory,
            "cutlist-settings.json");

        try
        {
            File.WriteAllText(
                settingsPath,
                """
                {
                  "DefaultNameTemplate": "%Name% legacy",
                  "DefaultAuthor": "joerg",
                  "QuickTexts": [
                    "Werbung vollständig entfernt."
                  ]
                }
                """);

            var store =
                new CutlistSettingsStore(
                    settingsPath);

            var loaded =
                store.Load();

            Assert.NotNull(
                loaded);

            Assert.Equal(
                "joerg",
                loaded.DefaultAuthor);

            Assert.Equal(
                ["Werbung vollständig entfernt."],
                loaded.QuickTexts);
            Assert.Equal(BatchPublishedStoragePreference.Ask, loaded.PublishedBatchStorage);
        }
        finally
        {
            if (Directory.Exists(
                    tempDirectory))
            {
                Directory.Delete(
                    tempDirectory,
                    recursive: true);
            }
        }
    }

    [Theory]
    [InlineData((int)BatchPublishedStoragePreference.Ask, "Ask")]
    [InlineData((int)BatchPublishedStoragePreference.SaveLocally, "SaveLocally")]
    [InlineData((int)BatchPublishedStoragePreference.EnqueueDirectly, "EnqueueDirectly")]
    public void PublishedBatchStorageSurvivesReopeningSettings(int preference, string storedName)
    {
        var directory = Directory.CreateTempSubdirectory("can-batch-preference-");
        try
        {
            var file = Path.Combine(directory.FullName, "cutlist-settings.json");
            new CutlistSettingsStore(file).Save(new CutlistSettings
            {
                DefaultAuthor = "Jörg",
                QuickTexts = ["Grüße"],
                QuickText6 = "Übergänge",
                PublishedBatchStorage = (BatchPublishedStoragePreference)preference
            });
            var loaded = new CutlistSettingsStore(file).Load();
            Assert.NotNull(loaded);
            Assert.Equal((BatchPublishedStoragePreference)preference, loaded.PublishedBatchStorage);
            Assert.Equal("Jörg", loaded.DefaultAuthor);
            Assert.Equal(["Grüße"], loaded.QuickTexts);
            Assert.Equal("Übergänge", loaded.QuickText6);
            using var json = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
            Assert.Equal(storedName, json.RootElement.GetProperty("PublishedBatchStorage").GetString());
        }
        finally { directory.Delete(recursive: true); }
    }

    [Theory]
    [InlineData("\"unknown\"")]
    [InlineData("99")]
    [InlineData("1")]
    [InlineData("-1")]
    [InlineData("null")]
    [InlineData("true")]
    [InlineData("[]")]
    [InlineData("{\"value\":\"EnqueueDirectly\"}")]
    public void InvalidOptionalPublishedBatchPreferenceFallsBackToAskWithoutLosingOtherSettings(string jsonValue)
    {
        var directory = Directory.CreateTempSubdirectory("can-batch-invalid-preference-");
        try
        {
            var file = Path.Combine(directory.FullName, "cutlist-settings.json");
            File.WriteAllText(file, $$"""
                {
                  "DefaultAuthor": "Jörg",
                  "QuickTexts": ["Grüße"],
                  "QuickText6": "Übergänge",
                  "PublishedBatchStorage": {{jsonValue}}
                }
                """);
            var loaded = new CutlistSettingsStore(file).Load();
            Assert.NotNull(loaded);
            Assert.Equal(BatchPublishedStoragePreference.Ask, loaded.PublishedBatchStorage);
            Assert.Equal("Jörg", loaded.DefaultAuthor);
            Assert.Equal(["Grüße"], loaded.QuickTexts);
            Assert.Equal("Übergänge", loaded.QuickText6);
        }
        finally { directory.Delete(recursive: true); }
    }
}
