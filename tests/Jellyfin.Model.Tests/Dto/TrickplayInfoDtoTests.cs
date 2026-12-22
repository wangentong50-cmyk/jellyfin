using System.Text.Json;
using MediaBrowser.Model.Dto;
using Xunit;

namespace Jellyfin.Model.Tests.Dto
{
    public class TrickplayInfoDtoTests
    {
        [Fact]
        public void TrickplayInfoDto_JsonRoundTrip_Success()
        {
            var dto = new TrickplayInfoDto
            {
                Width = 320,
                Height = 180,
                TileWidth = 10,
                TileHeight = 10,
                ThumbnailCount = 42,
                Interval = 10000,
                Bandwidth = 123456
            };

            var json = JsonSerializer.Serialize(dto);
            var result = JsonSerializer.Deserialize<TrickplayInfoDto>(json);

            Assert.Equal(dto, result);
        }

        [Fact]
        public void TrickplayInfoDto_DeserializeFromApiJson_Success()
        {
            // The shape returned by GET /Users/{userId}/Items/{itemId} and
            // posted back to POST /Items/{itemId}.
            const string json = """
                {
                    "Width": 320,
                    "Height": 180,
                    "TileWidth": 10,
                    "TileHeight": 10,
                    "ThumbnailCount": 42,
                    "Interval": 10000,
                    "Bandwidth": 123456
                }
                """;

            var result = JsonSerializer.Deserialize<TrickplayInfoDto>(json);

            Assert.NotNull(result);
            Assert.Equal(320, result.Width);
            Assert.Equal(180, result.Height);
            Assert.Equal(10, result.TileWidth);
            Assert.Equal(10, result.TileHeight);
            Assert.Equal(42, result.ThumbnailCount);
            Assert.Equal(10000, result.Interval);
            Assert.Equal(123456, result.Bandwidth);
        }
    }
}
