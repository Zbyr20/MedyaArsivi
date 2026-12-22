using Arsiv.Entities;

namespace Arsiv.Business.YapayZeka
{
    // Arayüz katmanı yalnızca bu sözleşmeyi bilir; arkasında Foundry Local,
    // Ollama ya da başka bir servis olabilir. Uygulaması yapay zeka adımında yazılacak.
    public interface IYapayZekaServisi
    {
        bool GorselDestekli { get; }

        Task<EtiketOnerisi> EtiketOnerAsync(string resimYolu);
        Task<AramaKriteri> AramayiYorumlaAsync(string cumle);
        Task<string> OzetCikarAsync(string metin);
    }
}