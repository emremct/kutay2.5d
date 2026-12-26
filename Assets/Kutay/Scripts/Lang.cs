using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Turkish first; English on request.</summary>
    public static class Lang
    {
        public static bool Tr = true; static readonly Dictionary<string, (string tr, string en)> t = new Dictionary<string, (string, string)> {
            { "press", ("Başlamak için tıkla", "Click to start") }, { "press_t", ("Başlamak için dokun", "Tap to start") }, { "tag", ("Robotlar kedisini kaçırdı. Geri alacak.", "The robots took his cat. He wants it back.") },
            { "story1", ("Yıl 2087. Neo İstanbul'un çatıları artık robotların.", "2087. The roofs of Neo Istanbul belong to the robots now.") }, { "story2", ("Bu gece Boncuk'u da aldılar.", "Tonight they took Boncuk too.") }, { "story3", ("İşte bu olmadı.", "That was a mistake.") },
            { "h_move", ("A ve D ile yürü, fareyle nişan al", "Walk with A and D, aim with the mouse") }, { "h_shoot", ("Sol tıkla ateş et. Şu sandıkları bir yokla.", "Left click to shoot. Try those crates.") }, { "h_jump", ("Boşluk ile zıpla. Uzun basarsan daha yükseğe çıkarsın.", "Space to jump. Hold it to go higher.") }, { "h_robot", ("Önünde bir bekçi var. Kolunu vurursan silahı düşer.", "A guard ahead. Shoot the arm and the gun drops.") },
            { "h_slow", ("Sağ tık ya da Shift: zaman yavaşlar", "Right click or Shift: time slows down") }, { "h_shotgun", ("Pompalı fena teper. Havada aşağı sıkarsan seni yukarı fırlatır.", "The shotgun kicks hard. Fire it down in the air and it throws you up.") }, { "h_drone", ("Dronun pervanesini vur, dengesi bozulsun", "Shoot a drone's rotor and it loses its balance") }, { "h_swing", ("Konteynerler zincirde sallanıyor. Zamanını kolla.", "The containers swing on chains. Pick your moment.") },
            { "h_fan", ("Pervanenin üstüne çık, gerisini rüzgâra bırak", "Step onto the fan and let the wind do the rest") }, { "h_limb", ("Bacağını vurduğun robot yere serilir", "Shoot a robot's legs and down it goes") }, { "h_lift", ("S ile eğil, koşarken basarsan kayarsın", "S to crouch. Press it while running to slide.") }, { "h_rocket", ("Roketatar kalabalığa birebir. Yakına sıkma.", "Rockets are perfect for crowds. Not up close.") }, { "h_cat", ("Boncuk şu kafeste! Dayan oğlum!", "Boncuk is in that cage! Hang on, boy!") },
            { "ht_move", ("Sol başparmağınla yürü, sağınla nişan al ve ateş et", "Left thumb walks, right thumb aims and shoots") }, { "ht_shoot", ("Sağ çubuğu sandıklara doğru çek", "Pull the right stick towards the crates") }, { "ht_jump", ("Zıplamak için oka bas ya da sol çubuğu yukarı it", "Press the arrow, or push the left stick up, to jump") }, { "ht_slow", ("Saat düğmesi zamanı yavaşlatır", "The clock button slows time") }, { "ht_lift", ("Dalga düğmesiyle eğil, koşarken basarsan kayarsın", "The wave button crouches. Press it while running to slide.") },
            { "tea", ("Çay iyi geldi", "Tea helps") }, { "got_shotgun", ("Pompalı tüfek", "Shotgun") }, { "got_smg", ("Hafif makineli", "Submachine gun") }, { "got_rocket", ("Roketatar", "Rocket launcher") }, { "check", ("Buraya kadar tamam", "Checkpoint") }, { "boss", ("DEV-1 uyandı", "DEV-1 is awake") }, { "bossname", ("DEV-1", "DEV-1") },
            { "dead", ("Toparlan Kutay", "Get up, Kutay") }, { "dead2", ("Ayağa kalk", "On your feet") }, { "dead3", ("Bir daha", "Once more") }, { "win", ("Boncuk kurtuldu", "Boncuk is free") }, { "win2", ("Hadi eve. Çay soğumasın.", "Let's go home. The tea is getting cold.") }, { "again", ("Bir daha oyna", "Play again") },
            { "time", ("Süre", "Time") }, { "kills", ("Hurdaya çıkan robot", "Robots scrapped") }, { "limbs", ("Kopan parça", "Parts shot off") }, { "deaths", ("Düştün", "Times down") }, { "acc", ("İsabet", "Accuracy") }, { "score", ("Puan", "Score") }, { "best", ("Rekor", "Best") },
            { "pause", ("Mola", "Paused") }, { "resume", ("Devam et", "Resume") }, { "restart", ("Baştan başla", "Start over") }, { "sound", ("Ses", "Sound") }, { "on", ("açık", "on") }, { "off", ("kapalı", "off") }, { "full", ("Tam ekran", "Fullscreen") }, { "language", ("Dil: Türkçe", "Language: English") }, { "assist", ("Kolay mod", "Easy mode") },
            { "keys", ("A D yürü   Boşluk zıpla   S eğil, kay\nFare nişan ve ateş   Sağ tık yavaş çekim\n1-4, Q, E silah   C kendini bırak   M ses   F tam ekran", "A D walk   Space jump   S crouch, slide\nMouse aim and fire   Right click slow motion\n1-4, Q, E guns   C go limp   M sound   F fullscreen") }, { "keys_t", ("Sol çubuk yürür, yukarı itince zıplar\nSağ çubuk nişan alır ve ateş eder", "Left stick walks, push it up to jump\nRight stick aims and shoots") }, { "rotate", ("Telefonu yan çevir", "Turn your phone sideways") },
        };
        public static string T(string k) => t.TryGetValue(k, out var v) ? (Tr ? v.tr : v.en) : k; public static bool Has(string k) => t.ContainsKey(k);
        public static void Set(bool tr) { Tr = tr; PlayerPrefs.SetInt("tr", tr ? 1 : 0); }
    }
}
