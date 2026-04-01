using quızman.Models;
using Microsoft.EntityFrameworkCore;

namespace quızman.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Questions.Any()) return;

            var questions = new List<Question>();

            // --- KOLAY (EASY) - 30 Soru ---
            var easyQuestions = new List<Question>
            {
                new Question { QuestionText = "Türkiye'nin başkenti neresidir?", OptionA = "İstanbul", OptionB = "Ankara", OptionC = "İzmir", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Hangi hayvan 'ormanların kralı' olarak bilinir?", OptionA = "Aslan", OptionB = "Kaplan", OptionC = "Fil", CorrectAnswer = 'A', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Güneş sistemindeki en büyük gezegen hangisidir?", OptionA = "Mars", OptionB = "Jüpiter", OptionC = "Satürn", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Bilim" },
                new Question { QuestionText = "Hangisi bir ana renktir?", OptionA = "Yeşil", OptionB = "Turuncu", OptionC = "Mavi", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Bir haftada kaç gün vardır?", OptionA = "5", OptionB = "7", OptionC = "10", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Sıvı haldeki su donunca ne olur?", OptionA = "Buhar", OptionB = "Gaz", OptionC = "Buz", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Bilim" },
                new Question { QuestionText = "En sadık dost olarak bilinen hayvan hangisidir?", OptionA = "Kedi", OptionB = "At", OptionC = "Köpek", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Hangi meyve sarı renklidir ve uzundur?", OptionA = "Elma", OptionB = "Muz", OptionC = "Çilek", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Futbol maçları kaç dakika oynanır?", OptionA = "45", OptionB = "60", OptionC = "90", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Spor" },
                new Question { QuestionText = "İstiklal Marşı'mızın şairi kimdir?", OptionA = "Atatürk", OptionB = "Mehmet Akif Ersoy", OptionC = "Ziya Gökalp", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Tarih" },
                new Question { QuestionText = "Hangisi uçabilen bir memelidir?", OptionA = "Yarasa", OptionB = "Kartal", OptionC = "Sinek", CorrectAnswer = 'A', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Mıknatıs hangisini çeker?", OptionA = "Tahta", OptionB = "Demir", OptionC = "Plastik", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Bilim" },
                new Question { QuestionText = "Karınca kaç bacaklıdır?", OptionA = "4", OptionB = "6", OptionC = "8", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Gökkuşağında kaç renk vardır?", OptionA = "5", OptionB = "7", OptionC = "9", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Hangi organımız kan pompalar?", OptionA = "Akciğer", OptionB = "Mide", OptionC = "Kalp", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Bilim" },
                new Question { QuestionText = "Uyumak için nereye gideriz?", OptionA = "Mutfak", OptionB = "Yatak", OptionC = "Banyo", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Gökyüzü gündüz hangi renktir?", OptionA = "Mavi", OptionB = "Siyah", OptionC = "Kırmızı", CorrectAnswer = 'A', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Ekmek neyden yapılır?", OptionA = "Şeker", OptionB = "Un", OptionC = "Tuz", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "En yavaş hareket eden hayvan hangisidir?", OptionA = "Tavşan", OptionB = "Kaplumbağa", OptionC = "Çita", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Hangi ulaşım aracı raylar üzerinde gider?", OptionA = "Otobüs", OptionB = "Gemi", OptionC = "Tren", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Teknoloji" },
                new Question { QuestionText = "Dişlerimizi neyle fırçalarız?", OptionA = "Tarak", OptionB = "Fırça", OptionC = "Sabun", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Tavuktan ne çıkar?", OptionA = "Süt", OptionB = "Yumurta", OptionC = "Yün", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Güneş nereden doğar?", OptionA = "Doğu", OptionB = "Batı", OptionC = "Kuzey", CorrectAnswer = 'A', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Balığı kim tutar?", OptionA = "Çiftçi", OptionB = "Balıkçı", OptionC = "Kasap", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "İnek ne içmez?", OptionA = "Su", OptionB = "Süt", OptionC = "Limonata", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Kışın ne yağar?", OptionA = "Güneş", OptionB = "Çamur", OptionC = "Kar", CorrectAnswer = 'C', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Kediler nasıl ses çıkarır?", OptionA = "Hav", OptionB = "Miyav", OptionC = "Mee", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Hayvanlar" },
                new Question { QuestionText = "Telefonla ne yapılır?", OptionA = "Konuşulur", OptionB = "Yenir", OptionC = "Giyilir", CorrectAnswer = 'A', Difficulty = "Kolay", Category = "Teknoloji" },
                new Question { QuestionText = "Yemek yemek için ne kullanılır?", OptionA = "Kaşık", OptionB = "Kalem", OptionC = "Silgi", CorrectAnswer = 'A', Difficulty = "Kolay", Category = "Genel Kültür" },
                new Question { QuestionText = "Ayakkabı nereye giyilir?", OptionA = "Ele", OptionB = "Ayağa", OptionC = "Başa", CorrectAnswer = 'B', Difficulty = "Kolay", Category = "Genel Kültür" }
            };

            // --- NORMAL - 30 Soru ---
            var normalQuestions = new List<Question>
            {
                new Question { QuestionText = "Dünya'nın en yüksek dağı hangisidir?", OptionA = "K2", OptionB = "Everest", OptionC = "Ağrı Dağı", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Genel Kültür" },
                new Question { QuestionText = "Yerçekimi kanununu kim bulmuştur?", OptionA = "Einstein", OptionB = "Newton", OptionC = "Galileo", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Hangi ülke Avrupa kıtasında değildir?", OptionA = "Fransa", OptionB = "Almanya", OptionC = "Mısır", CorrectAnswer = 'C', Difficulty = "Normal", Category = "Ülkeler" },
                new Question { QuestionText = "Su kaç derecede kaynar?", OptionA = "50", OptionB = "100", OptionC = "150", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "İlk insanlı ay yolculuğu hangi yıl yapıldı?", OptionA = "1969", OptionB = "1972", OptionC = "1955", CorrectAnswer = 'A', Difficulty = "Normal", Category = "Tarih" },
                new Question { QuestionText = "Eyfel Kulesi hangi şehirdedir?", OptionA = "Londra", OptionB = "Roma", OptionC = "Paris", CorrectAnswer = 'C', Difficulty = "Normal", Category = "Ülkeler" },
                new Question { QuestionText = "Kızılırmak hangi denize dökülür?", OptionA = "Ege", OptionB = "Akdeniz", OptionC = "Karadeniz", CorrectAnswer = 'C', Difficulty = "Normal", Category = "Genel Kültür" },
                new Question { QuestionText = "Shakespeare'in ünlü eseri hangisidir?", OptionA = "Faust", OptionB = "Hamlet", OptionC = "Suç ve Ceza", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Film/Dizi" },
                new Question { QuestionText = "Hangisi bir programlama dilidir?", OptionA = "HTML", OptionB = "Python", OptionC = "HTTP", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Teknoloji" },
                new Question { QuestionText = "İnsan vücudunda kaç kemik vardır?", OptionA = "106", OptionB = "206", OptionC = "306", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Osmanlı Devleti'nin kurucusu kimdir?", OptionA = "Fatih Sultan Mehmet", OptionB = "Osman Bey", OptionC = "Kanuni", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Tarih" },
                new Question { QuestionText = "Pusula neyi gösterir?", OptionA = "Kuzey", OptionB = "Güney", OptionC = "Batı", CorrectAnswer = 'A', Difficulty = "Normal", Category = "Genel Kültür" },
                new Question { QuestionText = "Hangi gezegen 'Kızıl Gezegen' olarak bilinir?", OptionA = "Mars", OptionB = "Venüs", OptionC = "Merkür", CorrectAnswer = 'A', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Atomun çekirdeğinde hangisi bulunmaz?", OptionA = "Proton", OptionB = "Elektron", OptionC = "Nötron", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Türkiye Cumhuriyeti kaç yılında kuruldu?", OptionA = "1920", OptionB = "1923", OptionC = "1938", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Tarih" },
                new Question { QuestionText = "En çok uydusu olan gezegen hangisidir?", OptionA = "Dünya", OptionB = "Satürn", OptionC = "Büyük Ayı", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Mona Lisa tablosu kime aittir?", OptionA = "Picasso", OptionB = "Da Vinci", OptionC = "Van Gogh", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Genel Kültür" },
                new Question { QuestionText = "Asal sayı olan çift sayı hangisidir?", OptionA = "2", OptionB = "4", OptionC = "6", CorrectAnswer = 'A', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Karbonhidratsız beslenme nedir?", OptionA = "Vegan", OptionB = "Keto", OptionC = "Vejetaryen", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Yüzölçümü en büyük ülke hangisidir?", OptionA = "ABD", OptionB = "Çin", OptionC = "Rusya", CorrectAnswer = 'C', Difficulty = "Normal", Category = "Ülkeler" },
                new Question { QuestionText = "Hangi vitamin güneşten alınır?", OptionA = "A", OptionB = "C", OptionC = "D", CorrectAnswer = 'C', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Atatürk'ün doğum yılı kaçtır?", OptionA = "1881", OptionB = "1938", OptionC = "1923", CorrectAnswer = 'A', Difficulty = "Normal", Category = "Tarih" },
                new Question { QuestionText = "İnternetin atası sayılan ağ hangisidir?", OptionA = "ARPANET", OptionB = "Ethernet", OptionC = "Intranet", CorrectAnswer = 'A', Difficulty = "Normal", Category = "Teknoloji" },
                new Question { QuestionText = "Bir üçgenin iç açıları toplamı kaçtır?", OptionA = "90", OptionB = "180", OptionC = "360", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Hangi hayvanın sütü pembedir?", OptionA = "Zürafa", OptionB = "Su Aygırı", OptionC = "Fil", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Hayvanlar" },
                new Question { QuestionText = "Kaç kıta vardır?", OptionA = "5", OptionB = "7", OptionC = "9", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Genel Kültür" },
                new Question { QuestionText = "Nobel ödülleri hangi ülkede verilir?", OptionA = "İsviçre", OptionB = "İsveç", OptionC = "Norveç", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Genel Kültür" },
                new Question { QuestionText = "Periyodik tabloda 'Au' neyin sembolüdür?", OptionA = "Gümüş", OptionB = "Altın", OptionC = "Bakır", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Ampulü kim icat etmiştir?", OptionA = "Tesla", OptionB = "Edison", OptionC = "Bell", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Bilim" },
                new Question { QuestionText = "Spider-Man'in gerçek adı nedir?", OptionA = "Tony Stark", OptionB = "Peter Parker", OptionC = "Bruce Wayne", CorrectAnswer = 'B', Difficulty = "Normal", Category = "Film/Dizi" }
            };

            // --- ZOR (HARD) - 30 Soru ---
            var hardQuestions = new List<Question>
            {
                new Question { QuestionText = "Kuantum mekaniğinin babası kimdir?", OptionA = "Bohr", OptionB = "Planck", OptionC = "Feynman", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Pi sayısının virgülden sonraki ilk 3 rakamı?", OptionA = "141", OptionB = "159", OptionC = "123", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Roma İmparatorluğu'nun başkenti neresiydi?", OptionA = "Atina", OptionB = "Roma", OptionC = "Kartaca", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "DNA'nın çift sarmal yapısını kim keşfetti?", OptionA = "Crick-Watson", OptionB = "Mendel", OptionC = "Pasteur", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Napoleon'un sürgün edildiği ada?", OptionA = "Sicilya", OptionB = "Elba", OptionC = "Saint Helena", CorrectAnswer = 'C', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "Dünya'nın çekirdeği hangi maddeden oluşur?", OptionA = "Silisyum", OptionB = "Demir-Nikel", OptionC = "Bakır", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Hangisi bir asal felsefe akımı değildir?", OptionA = "Stoisizm", OptionB = "Nihilizm", OptionC = "Vandalizm", CorrectAnswer = 'C', Difficulty = "Zor", Category = "Genel Kültür" },
                new Question { QuestionText = "En küçük kemik vücudun neresindedir?", OptionA = "El", OptionB = "Kulak", OptionC = "Burun", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Satrançta kaç kare vardır?", OptionA = "32", OptionB = "64", OptionC = "81", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Genel Kültür" },
                new Question { QuestionText = "Einstein'ın genel görelilik yılı?", OptionA = "1905", OptionB = "1915", OptionC = "1925", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Hangi dil daha eskidir?", OptionA = "Sümerice", OptionB = "Latince", OptionC = "Grekçe", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "Güneş'e en yakın yıldız hangisidir?", OptionA = "Sirius", OptionB = "Proxima Centauri", OptionC = "Betelgeuse", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "İnsan genomunda yaklaşık kaç gen vardır?", OptionA = "20,000", OptionB = "50,000", OptionC = "100,000", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Lale Devri hangi padişah dönemidir?", OptionA = "III. Ahmet", OptionB = "II. Mahmut", OptionC = "IV. Murat", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "Bir ışık yılı yaklaşık kaç kmdir?", OptionA = "9.5 Trilyon", OptionB = "1 Trilyon", OptionC = "500 Milyar", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "En sert doğal madde hangisidir?", OptionA = "Çelik", OptionB = "Elmas", OptionC = "Kuvars", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Hangi ülke G7 üyesi değildir?", OptionA = "Kanada", OptionB = "Rusya", OptionC = "İtalya", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Ülkeler" },
                new Question { QuestionText = "Fransız İhtilali hangi yıl başladı?", OptionA = "1776", OptionB = "1789", OptionC = "1812", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "Bilgisayarda 'Eniac' ne zaman icat edildi?", OptionA = "1935", OptionB = "1945", OptionC = "1955", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Teknoloji" },
                new Question { QuestionText = "Hangisi bir soy gaz değildir?", OptionA = "Neon", OptionB = "Helyum", OptionC = "Hidrojen", CorrectAnswer = 'C', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Machiavelli'nin en ünlü kitabı hangisidir?", OptionA = "Devlet", OptionB = "Prens", OptionC = "Toplum Sözleşmesi", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Genel Kültür" },
                new Question { QuestionText = "Hangi elementin kaynama noktası en yüksektir?", OptionA = "Tungsten", OptionB = "Demir", OptionC = "Altın", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Dünya'nın en derin noktası neresidir?", OptionA = "Bermuda", OptionB = "Mariana Çukuru", OptionC = "Hazar Gölü", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Genel Kültür" },
                new Question { QuestionText = "Schrödinger'in kedisi neyi anlatır?", OptionA = "Evrim", OptionB = "Süperpozisyon", OptionC = "Kaos Teorisi", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Amerika kıtasını kim keşfetti (İlk)?", OptionA = "Leif Erikson", OptionB = "Kristof Kolomb", OptionC = "Amerigo Vespucci", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "En çok element keşfeden bilim insanı?", OptionA = "Marie Curie", OptionB = "Humphry Davy", OptionC = "Dmitri Mendeleev", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Hangi gezegen ters döner?", OptionA = "Mars", OptionB = "Venüs", OptionC = "Neptün", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "Osmanlı'nın ilk başkenti neresidir?", OptionA = "Bursa", OptionB = "Edirne", OptionC = "Söğüt", CorrectAnswer = 'C', Difficulty = "Zor", Category = "Tarih" },
                new Question { QuestionText = "Matematikte 'Altın Oran' kaçtır?", OptionA = "1.618", OptionB = "3.141", OptionC = "2.718", CorrectAnswer = 'A', Difficulty = "Zor", Category = "Bilim" },
                new Question { QuestionText = "İnsan kalbi dakikada ortalama kaç kez atar?", OptionA = "50-60", OptionB = "70-80", OptionC = "90-100", CorrectAnswer = 'B', Difficulty = "Zor", Category = "Bilim" }
            };

            questions.AddRange(easyQuestions);
            questions.AddRange(normalQuestions);
            questions.AddRange(hardQuestions);

            context.Questions.AddRange(questions);
            context.SaveChanges();
        }
    }
}
