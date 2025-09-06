using System.Collections.Generic;

namespace Parcial2.Models
{
    public class YgoDetalles
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string HumanReadableCardType { get; set; } = string.Empty;
        public string FrameType { get; set; } = string.Empty;
        public string Race { get; set; } = string.Empty;
        public string Archetype { get; set; } = string.Empty;
        public string Attribute { get; set; } = string.Empty;
        public int? Level { get; set; }
        public int? Atk { get; set; }
        public int? Def { get; set; }
        public string YgoprodeckUrl { get; set; } = string.Empty;

        public List<string> ImageUrls { get; set; } = new();
        public List<string> SmallImageUrls { get; set; } = new();
        public List<string> CroppedImageUrls { get; set; } = new();

        public Precios CardPrices { get; set; } = new();
        public List<InfoSet> Sets { get; set; } = new();
    }

    public class Precios
    {
        public string Cardmarket { get; set; } = string.Empty;
        public string Tcgplayer { get; set; } = string.Empty;
        public string Ebay { get; set; } = string.Empty;
        public string Amazon { get; set; } = string.Empty;
        public string CoolStuffInc { get; set; } = string.Empty;
    }

    public class InfoSet
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Rarity { get; set; } = string.Empty;
        public string RarityCode { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
    }
}
