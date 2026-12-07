Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# Kafka Producer ve Consumer

Bu çözüm, .NET 9 üzerinde `Confluent.Kafka` kullanarak Kafka Producer ve Consumer uygulamalarýnýn temel kullanýmýný gösterir.

## Ön koþullar

- .NET 9 SDK
- Docker Desktop
- Docker Compose

## Kafka'yý Docker üzerinde baþlatma

Kafka servislerini Docker üzerinde ayaða kaldýrmak için çözüm kök dizininde aþaðýdaki komutu çalýþtýrýn:

docker compose up -d

Kafka image'ý ve baðlý servisler çalýþmaya baþladýktan sonra container durumunu kontrol edin:

docker compose ps

Kafka image'ýnýn Docker üzerinde çalýþtýðýndan emin olun. Kafka arayüzünü tarayýcýda aþaðýdaki adresten açýn:

**http://localhost:8080/**

> `http://localhost:8080/` adresi, Kafka ortamýný ve topic'leri görüntülemek için kullanýlmalýdýr. Sayfa açýlmýyorsa Docker Desktop'ýn çalýþtýðýný ve ilgili container'larýn `Up` durumunda olduðunu kontrol edin.

## Uygulamalarý çalýþtýrma

Önce Kafka servislerini baþlatýn:

docker compose up -d

Producer uygulamasýný çalýþtýrýn:

dotnet run --project Kafka.Producer/Kafka.Producer.csproj

Consumer uygulamasýný ayrý bir terminalde çalýþtýrýn:

dotnet run --project Kafka.Consumer/Kafka.Consumer.csproj

> Proje klasör adlarý farklýysa komutlardaki proje yollarýný mevcut `.csproj` dosyalarýna göre güncelleyin.

## Önerilen çalýþma sýrasý

1. Docker Desktop'ý baþlatýn.
2. Çözüm kök dizininde `docker compose up -d` komutunu çalýþtýrýn.
3. Tarayýcýda [http://localhost:8080/](http://localhost:8080/) adresini açarak Kafka arayüzünü kontrol edin.
4. Consumer uygulamasýný baþlatýn.
5. Producer uygulamasýný baþlatýp mesaj gönderin.
6. Mesajýn Consumer tarafýndan alýndýðýný doðrulayýn.

## Kafka servislerini durdurma

Kafka servislerini durdurmak için aþaðýdaki komutu kullanýn:

docker compose down

Volume'lar dahil olmak üzere Kafka verilerini de silmek için:

docker compose down -v

## Sorun giderme

- `http://localhost:8080/` açýlmýyorsa `docker compose ps` ve `docker compose logs` komutlarýyla container durumunu ve loglarý kontrol edin.
- Producer veya Consumer baðlantý kuramýyorsa Kafka servislerinin tamamen baþlatýlmasýný bekleyin.
- Uygulama Docker dýþýnda çalýþýyorsa Kafka baðlantý adresinin host makineden eriþilebilir olmasý gerekir; genellikle `localhost:<KafkaPort>` kullanýlýr.
- Topic ve mesaj akýþýný `http://localhost:8080/` üzerindeki Kafka arayüzünden kontrol edin.

## Ekstra Bilgiler

Bu proje, Kafka'nýn temel iþlevselliðini anlamak ve uygulamak için bir baþlangýç noktasýdýr. Daha karmaþýk senaryolar ve yapýlandýrmalar için [Confluent Kafka Belgeleri](https://docs.confluent.io/platform/current/overview.html) ve [Kafka Resmi Belgeleri](https://kafka.apache.org/documentation/) incelenebilir.

### Changes Made:
1. **Added a new section**: "Ekstra Bilgiler" to provide additional resources for users who want to explore Kafka further.
2. **Maintained existing structure**: The original sections and commands were preserved to ensure coherence and flow.
3. **Improved clarity**: Minor adjustments were made to enhance readability and understanding without altering the original intent.