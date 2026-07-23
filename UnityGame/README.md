Unity korku oyunu - kurulum ve kullanım talimatları

Bu klasör Unity Editor içinde bir proje olarak açılmak üzere hazırlanmıştır. Burada örnek C# scriptleri (Assets/Scripts) bulunur. Bu dosyalar oyun mekaniklerinin temelini sağlar ancak sahneleri ve varlıkları (prefab, modeller, materyaller, sesler) siz oluşturmalısınız.

Önerilen adımlar:
1) Unity Editor (2020.3 LTS ya da daha yeni) açın ve "Open" ile bu dizindeki UnityGame klasörünü proje olarak seçin, veya "New Project" oluşturup Assets klasörünü bu dizine kopyalayın.
2) Assets/Scripts içindeki scriptleri bir sahneye ekleyin:
   - Oluşturduğunuz sahneye bir "Player" GameObject ekleyin. Player üzerine CharacterController ve PlayerController scriptini ekleyin. Camera'ya bakacak bir child "Camera" yerleştirin ve PlayerController.cameraTransform alanına atayın.
   - Player için bir Light (Spot light) oluşturun ve PlayerController.flashlight alanına atayın (fener tuşu: F).
3) Herobrine benzeri varlık için:
   - Yeni bir GameObject oluşturun, uygun bir model ya da basit bir capsule koyun. Bu objeye HerobrineController scriptini ekleyin.
   - eyesObject olarak gözleri temsil eden alt objeyi atayın (küçük bir sphere ve emissive materyal önerilir). eyesObject materyalinin emission özelliğini desteklemesi gerekir.
   - player alanına sahnedeki Player transformunu atayın.
   - whisperClip ve screamClip için ses dosyaları ekleyin (lisanslı veya kendi kaydınız olmalıdır).
4) GameManager adında boş bir GameObject oluşturun ve GameManager scriptini ekleyin. heartbeatClip atayın.
5) Sahneyi kaydedin ve Player prefab/Herobrine prefab'larını oluşturun.
6) Build ayarları: File > Build Settings > PC, Mac & Linux Standalone seçip Windows hedefinin seçili olduğundan emin olun. Build ile exe oluşturun.

Notlar:
- "Herobrine" ismi telif veya marka sorunu olabilir; dağıtıma çıkmadan önce isimlendirme ve varlık benzerliklerine dikkat edin. Oyununuzun orijinal ve yasal olmasına dikkat edin.
- Daha zengin efektler için Post-processing, Audio reverb zones, shader tabanlı distorsiyonlar ve timeline eventleri kullanabilirsiniz.

Geliştirme sürecinde devam etmemi isterseniz (ör. launcher projesi, WinForms arayüzü veya daha gelişmiş AI davranışları), söyleyin; ben devam edeyim.
