using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Parcial2.Models;   

namespace Parcial2.Services      
{
    public class YgoService
    {
        private readonly HttpClient _http;
        private const string BaseEndpoint =
            "https://db.ygoprodeck.com/api/v7/cardinfo.php?archetype=Blue-Eyes";

        public int TotalCount { get; private set; }

        public YgoService(HttpClient http) => _http = http;

        public async Task<List<YgoCartas>> GetCardsAsync(int limit = 12, int offset = 0)
        {
            try
            {
                var json = await _http.GetStringAsync(BaseEndpoint);
                dynamic root = JsonConvert.DeserializeObject(json);
                var data = root?.data;
                if (data == null) return new List<YgoCartas>();

                TotalCount = (int)data.Count;

                var slice = new List<dynamic>();
                for (int i = offset; i < Math.Min(offset + limit, TotalCount); i++)
                    slice.Add(data[i]);

                var list = new List<YgoCartas>();
                foreach (var c in slice)
                {
                    string image = string.Empty;
                    try { image = c.card_images[0].image_url; } catch { }

                    string price = string.Empty;
                    string source = string.Empty;
                    try
                    {
                        var p = c.card_prices[0];
                        var pr = GetAnyPrice(p);      
                        price = pr.Price;
                        source = pr.Source;
                    }
                    catch { }

                    list.Add(new YgoCartas
                    {
                        Id = c.id,
                        Name = (string)c.name,
                        ImageUrl = image ?? string.Empty,
                        Price = price ?? string.Empty,
                        PriceSource = source ?? string.Empty,
                        YgoprodeckUrl = string.Empty   
                    });
                }

                return list;
            }
            catch
            {
                return new List<YgoCartas>();
            }
        }

        public async Task<YgoDetalles?> GetCardDetailsAsync(int id)
        {
            try
            {
                var json = await _http.GetStringAsync(
                    $"https://db.ygoprodeck.com/api/v7/cardinfo.php?id={id}");
                dynamic root = JsonConvert.DeserializeObject(json);
                var card = root?.data?[0];
                if (card == null) return null;

                var d = new YgoDetalles
                {
                    Id = card.id,
                    Name = card.name ?? string.Empty,
                    Description = card.desc ?? string.Empty,
                    Type = card.type ?? string.Empty,
                    HumanReadableCardType = card.humanReadableCardType ?? string.Empty,
                    FrameType = card.frameType ?? string.Empty,
                    Race = card.race ?? string.Empty,
                    Archetype = card.archetype ?? string.Empty,
                    Attribute = HasProp(card, "attribute") ? (string)card.attribute : string.Empty,
                    Level = HasProp(card, "level") ? (int?)card.level : null,
                    Atk = HasProp(card, "atk") ? (int?)card.atk : null,
                    Def = HasProp(card, "def") ? (int?)card.def : null,
                    YgoprodeckUrl = string.Empty
                };

                try
                {
                    foreach (var img in card.card_images)
                    {
                        if (HasProp(img, "image_url")) d.ImageUrls.Add((string)img.image_url);
                        if (HasProp(img, "image_url_small")) d.SmallImageUrls.Add((string)img.image_url_small);
                        if (HasProp(img, "image_url_cropped")) d.CroppedImageUrls.Add((string)img.image_url_cropped);
                    }
                }
                catch { }

                try
                {
                    var p = card.card_prices[0];
                    d.CardPrices.Cardmarket = TryRead(p, "cardmarket_price");
                    d.CardPrices.Tcgplayer = TryRead(p, "tcgplayer_price");
                    d.CardPrices.Ebay = TryRead(p, "ebay_price");
                    d.CardPrices.Amazon = TryRead(p, "amazon_price");
                    d.CardPrices.CoolStuffInc = TryRead(p, "coolstuffinc_price");
                }
                catch { }

                try
                {
                    foreach (var s in card.card_sets)
                    {
                        d.Sets.Add(new InfoSet
                        {
                            Name = s.set_name ?? string.Empty,
                            Code = s.set_code ?? string.Empty,
                            Rarity = s.set_rarity ?? string.Empty,
                            RarityCode = s.set_rarity_code ?? string.Empty,
                            Price = s.set_price ?? string.Empty
                        });
                    }
                }
                catch { }

                return d;
            }
            catch
            {
                return null;
            }
        }

        private sealed class PriceResult
        {
            public string Price { get; set; } = string.Empty;
            public string Source { get; set; } = string.Empty;
        }

        // Prioridad: tcgplayer -> cardmarket -> ebay -> amazon -> coolstuffinc
        private static PriceResult GetAnyPrice(dynamic p)
        {
            string[] keys = {
                "tcgplayer_price", "cardmarket_price",
                "ebay_price", "amazon_price", "coolstuffinc_price"
            };

            foreach (var k in keys)
            {
                var raw = TryRead(p, k);
                if (!string.IsNullOrWhiteSpace(raw))
                    return new PriceResult { Price = raw, Source = k };
            }
            return new PriceResult();
        }

        private static string TryRead(dynamic obj, string key)
        {
            try { return (string)obj[key] ?? string.Empty; }
            catch
            {
                try
                {
                    return key switch
                    {
                        "tcgplayer_price" => (string)obj.tcgplayer_price,
                        "cardmarket_price" => (string)obj.cardmarket_price,
                        "ebay_price" => (string)obj.ebay_price,
                        "amazon_price" => (string)obj.amazon_price,
                        "coolstuffinc_price" => (string)obj.coolstuffinc_price,
                        _ => string.Empty
                    } ?? string.Empty;
                }
                catch { return string.Empty; }
            }
        }

        private static bool HasProp(dynamic obj, string name)
        {
            try { var _ = obj[name]; return true; }
            catch
            {
                try
                {
                    var _ = name switch
                    {
                        "attribute" => obj.attribute,
                        "level" => obj.level,
                        "atk" => obj.atk,
                        "def" => obj.def,
                        _ => null
                    };
                    return _ != null;
                }
                catch { return false; }
            }
        }
    }
}
