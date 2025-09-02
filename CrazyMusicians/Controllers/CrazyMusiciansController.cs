using CrazyMusicians.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CrazyMusicians.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrazyMusiciansController : ControllerBase
    {
        private static List<CrazyMusician> _musicians = new List<CrazyMusician>
        {
            new CrazyMusician {Id=1,FirstName="Ahmet",LastName="Çalgı",Job="Ünlü çalgı çalar",FunFeature="Her zaman yanlış nota çalar, ama çok eğlenceli" },
            new CrazyMusician {Id=2,FirstName="Zeynep",LastName="Melodi",Job="Popüler melodi yazarı",FunFeature="Şarkıları yanlış anlaşılır ama çok popüler" },
            new CrazyMusician {Id=3,FirstName="Cemil",LastName="Akor",Job="Çılgın akorist",FunFeature="Akorları sık değişir, ama çok yetenekli." },
            new CrazyMusician {Id=4,FirstName="Fatma",LastName="Nota",Job="Süpriz nota yöneticisi",FunFeature="Nota üretirken sürprizler hazırlar." },
            new CrazyMusician {Id=5,FirstName="Hasan",LastName="Ritim",Job="Ritim canavarı",FunFeature="Her ritmi kendi tarzında yapar, hiç uymaz ama komiktir." },
            new CrazyMusician {Id=6,FirstName="Elif",LastName="Armoni",Job="Armoni ustası",FunFeature="Armonileri bazen yanlış çalar, ama çok yaratıcıdır." },
            new CrazyMusician {Id=7,FirstName="Ali",LastName="Perde",Job="Perde uygulayıcı",FunFeature="Farklı perdeyi farklı şekilde çalar, her zaman sürprizlidir." },
            new CrazyMusician {Id=8,FirstName="Ayşe",LastName="Rezonans",Job="Rezonans Uzmanı",FunFeature="Rezonans konusunda uzman, ama bazen çok gürültü çıkarır." },
            new CrazyMusician {Id=9,FirstName="Murat",LastName="Ton",Job="Tonlama Meraklısı",FunFeature="Tonlamadaki farklılıklar bazen komik, ama oldukça ilginç." },
            new CrazyMusician {Id=10,FirstName="Selin",LastName="Akor",Job="Akor sihirbazı",FunFeature="Akorları değiştirdiğinde bazen sihirli bir hava yaratır." }
        };

        [HttpGet]
        public IActionResult GetAllMusicians()
        {
            // IsDeleted = false olan tüm müzisyenleri seçip response için dönüştürüyoruz
            var response = _musicians
                .Where(r => r.IsDeleted == false)
                .Select(m => new MusicianListResponse
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Job = m.Job,
                    FunFeature = m.FunFeature
                })
                .ToList();

            // 200 OK ile listeyi dönüyoruz
            return Ok(response);
        }

        [HttpGet("details/{id:int:min(1)}")]
        public IActionResult GetMusicianDetail(int id)
        {
            // Id'ye göre müzisyen buluyoruz
            var musician = _musicians.FirstOrDefault(m => m.Id == id);
            if (musician is null)
                return NotFound("Müzisyen bulunamadı!!!"); // Bulamazsak 404 döndür

            // Response nesnesi oluşturuyoruz
            var response = new MusicianListResponse
            {
                Id = musician.Id,
                FirstName = musician.FirstName,
                LastName = musician.LastName,
                Job = musician.Job,
                FunFeature = musician.FunFeature
            };

            // 200 OK ile detay dönüyoruz
            return Ok(response);
        }

        [HttpPost]
        public IActionResult CreateMusician(MusicianAddRequest musician)
        {
            // Yeni müzisyen nesnesi oluşturuyoruz ve Id'yi mevcut listedeki max Id + 1 olarak veriyoruz
            var newMusician = new CrazyMusician
            {
                Id = _musicians.Max(m => m.Id) + 1,
                FirstName = musician.FirstName,
                LastName = musician.LastName,
                Job = musician.Job,
                FunFeature = musician.FunFeature
            };

            // Listeye ekle
            _musicians.Add(newMusician);

            // 201 Created döndür ve detay endpointine link ver
            return CreatedAtAction(nameof(GetMusicianDetail), new { id = newMusician.Id }, null);
        }

        [HttpPut("{id:int:min(1)}")]
        public IActionResult UpdateMusician(int id, [FromBody] MusicianUpdate musician)
        {
            // Güncellenecek müzisyeni bul
            var existingMusician = _musicians.FirstOrDefault(m => m.Id == id);
            if (existingMusician is null)
                return NotFound("Müzisyen bulunamadı!!!"); // Bulamazsak 404

            // PUT → tüm alanları güncelle, boş gelenler "" olacak şekilde set et
            existingMusician.FirstName = musician.FirstName ?? "";
            existingMusician.LastName = musician.LastName ?? "";
            existingMusician.Job = musician.Job ?? "";
            existingMusician.FunFeature = musician.FunFeature ?? "";

            return Ok(existingMusician); // Güncellenmiş nesneyi dön
        }

        [HttpPatch("{id:int:min(1)}")]
        public IActionResult PatchMusician(int id, [FromBody] MusicianUpdate patchMusician)
        {
            // NOT: Burada bir bug var, musician.Id hep 1 olarak kontrol edilmiş
            var musician = _musicians.FirstOrDefault(m => m.Id == 1);
            if (musician is null)
                return NotFound("Müzisyen bulunamadı!!!");

            // PATCH → sadece null olmayan alanları güncelle
            if (patchMusician.FirstName != null)
                musician.FirstName = patchMusician.FirstName;
            if (patchMusician.LastName != null)
                musician.LastName = patchMusician.LastName;
            if (patchMusician.Job != null)
                musician.Job = patchMusician.Job;
            if (patchMusician.FunFeature != null)
                musician.FunFeature = patchMusician.FunFeature;

            return Ok(musician); // Güncellenmiş nesneyi dön
        }

        [HttpDelete("{id:int:min(1)}")]
        public IActionResult DeleteMusician(int id)
        {
            // Silinecek müzisyeni bul
            var existingMusician = _musicians.FirstOrDefault(m => m.Id == id);
            if (existingMusician is null)
                return NotFound("Müzisyen bulunamadı!!!");

            if (existingMusician.IsDeleted)
                return BadRequest("Müzisyen zaten silinmiş!!!"); // Soft delete kontrolü

            // Soft delete → sadece IsDeleted true yap
            existingMusician.IsDeleted = true;

            // Başarı mesajı ile dön
            return Ok(new { message = "Müzisyen başarıyla silindi (soft delete)", deleted = existingMusician });
        }

        [HttpGet("search")]
        public IActionResult SearchMusicians([FromQuery] string? firstName, [FromQuery] string? lastName, [FromQuery] string? job)
        {
            // Arama → gönderilen parametrelere göre filtreleme yapıyoruz
            var result = _musicians
                .Where(m => !m.IsDeleted) // Silinmişleri filtrele
                .Where(m =>
                    (string.IsNullOrEmpty(firstName) || m.FirstName.Contains(firstName, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(lastName) || m.LastName.Contains(lastName, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(job) || m.Job.Contains(job, StringComparison.OrdinalIgnoreCase))
                ).ToList();

            if (!result.Any())
                return NotFound("Aramanıza uygun müzisyen bulunamadı!!!");

            return Ok(result); // Filtrelenmiş listeyi dön
        }

    }
}