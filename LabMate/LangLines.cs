// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

static class LangLines
{
    static readonly string[] Entered = ["Has entrado a {0}", "Ihr habt '{0}' betreten.", "Você entrou em: {0}", "Vous êtes à présent dans : {0}.", "You have entered {0}.", "{0}에 진입했습니다.", "Вы вошли в область {0}.", "คุณเข้าสู่ {0}", "あなたは{0}に入場しました。", "你已進入：{0}。"];
    static readonly HashSet<string> Locked = new(StringComparer.Ordinal) { "A porta está trancada", "A porta está trancada. Você precisa de uma chave de bronze para abri-la", "A porta está trancada. Você precisa de uma chave de ouro para abri-la", "A porta está trancada. Você precisa de uma chave de prata para abri-la", "Abgeschlossen", "C'est verrouillé", "Ce coffre est verrouillé", "Ce coffre est verrouillé : vous avez besoin d'une Clé au trésor pour l'ouvrir", "Ce mécanisme est verrouillé, il vous faut une clé pour l'ouvrir", "Cette porte est verrouillée. Vous avez besoin d'une Clé en argent pour l'ouvrir", "Cette porte est verrouillée. Vous avez besoin d'une Clé en bronze pour l'ouvrir", "Cette porte est verrouillée. Vous avez besoin d'une Clé en or pour l'ouvrir", "Die Pforte ist verschlossen. Doch ein Auge scheint zu fehlen", "Die Truhe ist verschlossen. Ihr braucht einen Schatztruhenschlüssel", "Die Tür ist verschlossen", "Diese Truhe ist verschlossen", "Diese Tür ist verschlossen. Sie lässt sich nur mit einem bronzenen Schlüssel öffnen", "Diese Tür ist verschlossen. Sie lässt sich nur mit einem goldenen Schlüssel öffnen", "Diese Tür ist verschlossen. Sie lässt sich nur mit einem silbernen Schlüssel öffnen", "Dieser Mechanismus ist verschlossen, du brauchst einen Schlüssel, um ihn zu öffnen", "El cofre está cerrado", "El portón está cerrado, pero parece faltarle un ojo…", "Esta puerta está cerrada. Necesitas una Llave de Bronce para abrirla", "Esta puerta está cerrada. Necesitas una Llave de Oro para abrirla", "Esta puerta está cerrada. Necesitas una Llave de Plata para abrirla", "Este cofre está cerrado. Se requiere una Llave de Tesoro para abrirlo", "Este mecanismo está bloqueado, necesitas una llave para abrirlo", "Este mecanismo está travado. Você precisa de uma chave para abri-lo", "Está cerrado", "It's locked", "La porte est verrouillée", "La porte est verrouillée. On dirait qu'il lui manque un œil…", "La puerta está bloqueada", "Não abre", "O baú está trancado", "O baú está trancado e requer uma chave do tesouro", "O portão está trancado, mas parece estar faltando um olho", "The door is locked", "The gate is locked, but it appears to be missing an eye", "This chest is locked", "This chest is locked. A Treasure Key is required to open it", "This door is locked. You need a Bronze Key to open it", "This door is locked. You need a Golden Key to open it", "This door is locked. You need a Silver Key to open it", "This mechanism is locked, you need a key to open it", "Врата закрыты, но, кажется, в них не хватает глаза…", "Дверь заперта", "Дверь заперта. Для неё нужен бронзовый ключ", "Дверь заперта. Для неё нужен золотой ключ", "Дверь заперта. Для неё нужен серебряный ключ", "Заблокировано", "Сундук заперт", "Этот механизм заблокирован, для его открытия нужен ключ", "Этот сундук закрыт. Для него нужен ключ от сокровищницы", "กลไกนี้ล็อกอยู่ คุณต้องหากุญแจมาเปิด", "ประตูล็อกอยู่", "ประตูล็อกอยู่ คุณต้องการ กุญแจทอง ในการเปิดมัน", "ประตูล็อกอยู่ คุณต้องการ กุญแจทองแดง ในการเปิดมัน", "ประตูล็อกอยู่ คุณต้องการ กุญแจเงิน ในการเปิดมัน", "ประตูล็อกอยู่ แต่เหมือนจะมีดวงตาหายไป 1 ดวง", "มันถูกล็อก", "หีบถูกล็อก คุณจะเปิดมันได้ด้วยการใช้ กุญแจสมบัติ", "หีบสมบัตินี้ถูกล็อกไว้", "この宝箱には鍵がかかっています", "この宝箱には鍵がかかっています。開けるには宝の鍵が必要です", "この扉には鍵がかかっています。開けるには金の鍵が必要です", "この扉には鍵がかかっています。開けるには銀の鍵が必要です", "この扉には鍵がかかっています。開けるには銅の鍵が必要です", "この機構はロックされており、開くためには鍵が必要です", "この門には鍵がかかっているが、目が一つ足りないようだ…", "上著鎖", "扉は鍵がかかっています", "此機關已鎖定，你需要一把鑰匙來打開它", "此門已上鎖", "無法開啟，好像少了個眼睛……", "這個保險箱上鎖了。你需要一個寶藏鑰匙", "這個箱子被鎖住了", "鍵がかかっています", "門被鎖住了。你需要一把白銀鑰匙來打開它", "門被鎖住了。你需要一把青銅鑰匙來打開它", "門被鎖住了。你需要一把黃金鑰匙來打開它", "관문은 잠겨있습니다. 눈 한쪽이 없는 것 같군요", "문이 잠겨있습니다", "이 기계 장치는 잠겨 있습니다. 열려면 열쇠가 필요합니다", "잠겨있습니다", "잠긴 문입니다. 문을 열려면 금 열쇠가 필요합니다", "잠긴 문입니다. 문을 열려면 동색 열쇠가 필요합니다", "잠긴 문입니다. 문을 열려면 은 열쇠가 필요합니다", "잠긴 상자입니다", "잠긴 상자입니다. 상자를 열려면 보물 열쇠가 필요합니다" };
    static readonly HashSet<string> AtlasOne = new(StringComparer.Ordinal) { "Du hast einen Atlas-Fertigkeitspunkt erhalten", "Has recibido un punto de habilidad del Atlas", "Você recebeu 1 ponto de habilidade do Atlas", "Vous avez reçu un point de Talent de l'Atlas", "You have received an Atlas Skill Point", "Вы получили очко пассивных умений Атласа", "คุณได้รับแต้มพาสซีฟแอตลาส 1 แต้ม", "アトラススキルポイントを1ポイント入手しました", "你收到 1 點輿圖天賦點", "아틀라스 스킬 포인트를 획득했습니다" };
    static readonly string[] AtlasMany = ["Du hast {0} Atlas-Fertigkeitspunkte erhalten.", "Has recibido {0} puntos de habilidad del Atlas.", "Você recebeu {0} pontos de habilidades do Atlas.", "Vous avez reçu {0} points de Talent de l'Atlas.", "You have received {0} Atlas Skill Points.", "Вы получили очков пассивных умений Атласа: {0}.", "คุณได้รับแต้มพาสซีฟแอตลาส {0} แต้ม", "アトラススキルポイントを{0}ポイント入手しました。", "你收到 {0} 點輿圖天賦點。", "아틀라스 스킬 포인트 {0}포인트를 획득했습니다."];

    static readonly HashSet<string> FontShrine = new(StringComparer.Ordinal) { "Be twice blessed", "Soyez doublement béni", "Seid doppelt gesegnet", "二度祝福を受けよ", "2회 축복받습니다", "Seja abençoado duas vezes", "Будь дважды благословлен", "Sé bendecido dos veces", "จงรับพรสองหน", "二次祝福" };

    static string Bare(string s) => s.Trim().TrimEnd('.', '。').TrimEnd();

    static bool Fits(string text, string template)
    {
        var at = template.IndexOf("{0}", StringComparison.Ordinal);
        if (at < 0)
        {
            return Bare(text) == Bare(template);
        }
        var head = template[..at];
        var tail = Bare(template[(at + 3)..]);
        var t = Bare(text);
        return t.Length > head.Length + tail.Length && t.StartsWith(head, StringComparison.Ordinal) && t.EndsWith(tail, StringComparison.Ordinal);
    }

        public static bool IsEntered(string text) => Entered.Any(e => Fits(text, e));

    static readonly string[] EnteredCodes = ["es", "de", "pt", "fr", "en", "ko", "ru", "th", "ja", "zh"];

        public static string? EnteredLanguage(string text)
    {
        for (var i = 0; i < Entered.Length; i++)
        {
            if (Fits(text, Entered[i]))
            {
                return EnteredCodes[i];
            }
        }
        return null;
    }

        public static bool IsLocked(string text) => text.Contains("is locked", StringComparison.Ordinal) || Locked.Contains(Bare(text));

        public static bool IsFontShrine(string text) => FontShrine.Contains(Bare(text));

        public static bool IsAtlasPoint(string text) => AtlasOne.Contains(Bare(text)) || AtlasMany.Any(a => Fits(text, a));
}
