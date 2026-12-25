# Don't Wake It: Oyun Analizi

Mimariden önceki analiz. Kuralların kaynağı [GDD](../Dont-Wake-It-GDD.pdf).

## 1. Oyunun kuralları

Amacımız, yetkili ekip gelene kadar yer altındaki bir laboratuvarda "Deney 07" isimli deneysel yumurtanın bakımını yapıp kırılmasını önlemek. Oyun, masanın üzerindeki "Start Experiment" tuşuna basınca beş dakikalık geri sayım ile başlıyor.

Yumurtanın beş durumu var: uyku, sıcaklama, üşüme, anksiyete ve kırılma. Bunlardan üçü semptom: sıcaklama, üşüme ve anksiyete. Semptomları masadaki cihazlarla tedavi ediyoruz: sıcaklayınca fan, üşüyünce ısıtıcı, anksiyetik olunca müzik kutusu. Bir cihazı çalıştırmak için ilgili tuşu basılı tutuyoruz.

Semptom bitince tuşu bir saniye içinde bırakırsak yumurta uykuya döner. Bırakmazsak fazla ısıtılan yumurta sıcaklar, fazla soğutulan yumurta üşür, fazla müzik dinleyen yumurta yeniden anksiyetik olur.

Ekranda görünmeyen gizli bir tehlike barı var. Semptom varken hiçbir şey yapmazsak bar yavaşça dolar, yanlış tedavide daha hızlı dolar, doğru tedavide azalır. Bar maksimuma ulaşınca yumurta çatlar. Çatlaklar kalıcıdır.

İlk iki çatlaktan sonra yumurta uykuya döner. Üçüncü çatlakta kırılır ve oyunu kaybederiz. Beş dakika boyunca yumurtayı kırdırmadan dayanırsak kazanırız.

## 2. İsimler ve fiiller

**İsimler:** yumurta, yumurta durumu, semptom, tedavi ilerlemesi, tehlike barı, çatlak, Start Experiment tuşu, cihaz tuşları, ısıtıcı, fan, müzik kutusu, geri sayım

**Fiiller:** başlatmak, basılı tutmak, bırakmak, çalıştırmak, durdurmak, tedavi etmek, dolmak, azalmak, çatlamak, uykuya dönmek, kırılmak, kazanmak, kaybetmek

| İsim | Ne yapar? | Ona ne yapılır? |
| --- | --- | --- |
| Yumurta | Uyur, semptom gösterir, çatlar, kırılır | Tedavi edilir |
| Cihaz tuşu | Cihazını çalıştırır, durdurur | Basılı tutulur, bırakılır |
| Cihaz (ısıtıcı, fan, müzik kutusu) | Isıtır, soğutur, müzik çalar | Çalıştırılır, durdurulur |
| Tehlike barı | Dolar, azalır, maksimuma ulaşır | Sıfırlanır |
| Tedavi ilerlemesi | Artar, azalır, tamamlanır | Sıfırlanır |
| Çatlak | Birikir, kalıcıdır | Sayılır, gösterilir |
| Start Experiment tuşu | Oyunu başlatır | Basılır |
| Geri sayım | Azalır, sıfıra ulaşır | Başlatılır, durdurulur, gösterilir |

## 3. Scriptler

Toplam **23 script**. Yollar `Assets/!Project/_Scripts/` altındadır.

| No | Script | Klasör | Tür | Tek işi |
| --- | --- | --- | --- | --- |
| 1 | `GameManager` | `Core/` | MonoBehaviour | Turu yönetir: başlangıç, kalan süre, çatlak sayısı, sonuç |
| 2 | `EndingDirector` | `Core/` | MonoBehaviour | Kazanma ve kaybetme sahnelerini oynatır |
| 3 | `GameConfig` | `Core/` | ScriptableObject | Denge ayarlarını tutar: dakikalara göre bekleme ve çatlama süreleri, tedavi süresi |
| 4 | `PlayerController` | `Player/` | MonoBehaviour | Fareyi okur, tıklanan tuşu bulur, basılı cihazı bildirir |
| 5 | `PlayerCameraController` | `Player/` | MonoBehaviour | Kamerayı küçük açılarla döndürür |
| 6 | `IEggState` | `Interfaces/` | Interface | Ortak sözleşme: `Enter`, `Tick`, `Exit` |
| 7 | `Egg` | `Gameplay/` | MonoBehaviour | Aktif durumu, tehlikeyi, ilerlemeyi ve tempo sürelerini tutar, durumu değiştirir |
| 8 | `SymptomState` | `Gameplay/` | Abstract class | Üç semptomun ortak tehlike, ilerleme ve bırakma süresi hesabını yapar |
| 9 | `SleepingState` | `Gameplay/` | Class | Bekler, sonra rastgele bir semptom seçer |
| 10 | `ColdState` | `Gameplay/` | Class | Doğru cihaz ısıtıcı, fazlası `HotState` |
| 11 | `HotState` | `Gameplay/` | Class | Doğru cihaz fan, fazlası `ColdState` |
| 12 | `AgitatedState` | `Gameplay/` | Class | Doğru cihaz müzik kutusu, fazlası yeniden `AgitatedState` |
| 13 | `HatchingState` | `Gameplay/` | Class | Üçüncü çatlakta yumurtayı dondurur, çıkışı yoktur |
| 14 | `DeviceType` | `Gameplay/` | Enum | Cihazları adlandırır: yok, ısıtıcı, fan, müzik kutusu |
| 15 | `Device` | `Gameplay/` | MonoBehaviour | Cihazı çalıştırır ve durdurur. Üç cihaz aynı scripti kullanır |
| 16 | `CrackChannel` | `Gameplay/` | ScriptableObject | Çatlak haberini duyurur |
| 17 | `ShellDamageView` | `Gameplay/` | MonoBehaviour | Haberi duyar, kabuktaki çatlağı gösterir |
| 18 | `CrackAudio` | `Gameplay/` | MonoBehaviour | Haberi duyar, çatlak sesini çalar |
| 19 | `EggView` | `Gameplay/` | MonoBehaviour | Titreme, nabız, sallanma ve buharı gösterir |
| 20 | `EggAudio` | `Gameplay/` | MonoBehaviour | Semptom seslerini ve tehlikeye göre hızlanan kalp atışını çalar |
| 21 | `ClockView` | `UI/` | MonoBehaviour | Kalan süreyi masadaki saatte gösterir |
| 22 | `GameState` | `Core/` | Enum | Turun durumlarını adlandırır: bekliyor, oynanıyor, kazanıldı, kaybedildi |
| 23 | `StartButton` | `Gameplay/` | MonoBehaviour | Basılınca `GameManager`'a turu başlatmasını söyler |

### Desenler

- **State:** `Egg` durum makinesidir. `IEggState` sözleşmedir. Beş somut durum 9-13 numaralardır.
- **Observer:** `GameManager` çatlağı `CrackChannel` üzerinden duyurur. `ShellDamageView` ve `CrackAudio` birbirini bilmeden dinler. `OnEnable` içinde abone olur, `OnDisable` içinde çıkarlar.

### Bir karede sıra

`GameManager` yönetir:

1. Basılı cihazı `PlayerController`'dan alır.
2. Kalan süreyi azaltır.
3. `Egg`'i o cihazla çalıştırır.
4. Tehlike dolduysa çatlak sayısını bir artırır ve duyurur.
5. Çatlak 1 veya 2 ise yumurta uykuya döner, 3 ise kırılır ve oyun kaybedilir.
6. Oyun kaybedilmediyse ve süre sıfırsa oyun kazanılır.

### Yazma sırası

1. `GameState`, `GameManager`, `ClockView`, `StartButton`
2. `GameConfig`, `DeviceType`, `IEggState`, `Egg`, `SleepingState`, `SymptomState`, `ColdState`
3. `PlayerController` tuşları, `Device`
4. `HotState`, `AgitatedState`
5. `CrackChannel`, `ShellDamageView`, `CrackAudio`, `HatchingState`
6. `EggView`, `EggAudio`
7. `EndingDirector`
