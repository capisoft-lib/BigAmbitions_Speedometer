#!/usr/bin/env python3
"""Generate Speedometer locale JSON files for all 22 game languages."""

from __future__ import annotations

import json
from pathlib import Path

OUT = Path(__file__).resolve().parents[1] / "Locales"

LOCALES: dict[str, dict[str, str]] = {
    "en": {
        "speedometer_options_header": "Speedometer",
        "speedometer_options_style": "Display style",
        "speedometer_options_style_analog": "Analog dial",
        "speedometer_options_style_numeric": "Numeric panel",
        "speedometer_options_mph": "Use miles per hour (mph)",
        "speedometer_options_car": "Show in car (outdoor map only)",
        "speedometer_options_scale": "HUD size (%)",
        "speedometer_options_offset_x": "Offset from right edge",
        "speedometer_options_offset_y": "Offset from bottom edge",
    },
    "fr": {
        "speedometer_options_header": "Compteur de vitesse",
        "speedometer_options_style": "Style d'affichage",
        "speedometer_options_style_analog": "Cadran analogique",
        "speedometer_options_style_numeric": "Panneau numérique",
        "speedometer_options_mph": "Afficher en miles par heure (mph)",
        "speedometer_options_car": "Afficher en voiture (carte extérieure)",
        "speedometer_options_scale": "Taille du HUD (%)",
        "speedometer_options_offset_x": "Décalage depuis la droite",
        "speedometer_options_offset_y": "Décalage depuis le bas",
    },
    "de": {
        "speedometer_options_header": "Tachometer",
        "speedometer_options_style": "Anzeigestil",
        "speedometer_options_style_analog": "Analoges Zifferblatt",
        "speedometer_options_style_numeric": "Digitale Anzeige",
        "speedometer_options_mph": "Meilen pro Stunde (mph) verwenden",
        "speedometer_options_car": "Im Auto anzeigen (nur Außenkarte)",
        "speedometer_options_scale": "HUD-Größe (%)",
        "speedometer_options_offset_x": "Abstand vom rechten Rand",
        "speedometer_options_offset_y": "Abstand vom unteren Rand",
    },
    "es": {
        "speedometer_options_header": "Velocímetro",
        "speedometer_options_style": "Estilo de visualización",
        "speedometer_options_style_analog": "Dial analógico",
        "speedometer_options_style_numeric": "Panel numérico",
        "speedometer_options_mph": "Usar millas por hora (mph)",
        "speedometer_options_car": "Mostrar en coche (solo mapa exterior)",
        "speedometer_options_scale": "Tamaño del HUD (%)",
        "speedometer_options_offset_x": "Desplazamiento desde el borde derecho",
        "speedometer_options_offset_y": "Desplazamiento desde el borde inferior",
    },
    "it": {
        "speedometer_options_header": "Tachimetro",
        "speedometer_options_style": "Stile di visualizzazione",
        "speedometer_options_style_analog": "Quadrante analogico",
        "speedometer_options_style_numeric": "Pannello numerico",
        "speedometer_options_mph": "Usa miglia all'ora (mph)",
        "speedometer_options_car": "Mostra in auto (solo mappa esterna)",
        "speedometer_options_scale": "Dimensione HUD (%)",
        "speedometer_options_offset_x": "Offset dal bordo destro",
        "speedometer_options_offset_y": "Offset dal bordo inferiore",
    },
    "pt-BR": {
        "speedometer_options_header": "Velocímetro",
        "speedometer_options_style": "Estilo de exibição",
        "speedometer_options_style_analog": "Mostrador analógico",
        "speedometer_options_style_numeric": "Painel numérico",
        "speedometer_options_mph": "Usar milhas por hora (mph)",
        "speedometer_options_car": "Mostrar no carro (apenas mapa externo)",
        "speedometer_options_scale": "Tamanho do HUD (%)",
        "speedometer_options_offset_x": "Deslocamento da borda direita",
        "speedometer_options_offset_y": "Deslocamento da borda inferior",
    },
    "ru": {
        "speedometer_options_header": "Спидометр",
        "speedometer_options_style": "Стиль отображения",
        "speedometer_options_style_analog": "Аналоговая шкала",
        "speedometer_options_style_numeric": "Цифровая панель",
        "speedometer_options_mph": "Использовать мили в час (mph)",
        "speedometer_options_car": "Показывать в машине (только внешняя карта)",
        "speedometer_options_scale": "Размер HUD (%)",
        "speedometer_options_offset_x": "Смещение от правого края",
        "speedometer_options_offset_y": "Смещение от нижнего края",
    },
    "pl": {
        "speedometer_options_header": "Prędkościomierz",
        "speedometer_options_style": "Styl wyświetlania",
        "speedometer_options_style_analog": "Tarcza analogowa",
        "speedometer_options_style_numeric": "Panel numeryczny",
        "speedometer_options_mph": "Używaj mil na godzinę (mph)",
        "speedometer_options_car": "Pokazuj w samochodzie (tylko mapa zewnętrzna)",
        "speedometer_options_scale": "Rozmiar HUD (%)",
        "speedometer_options_offset_x": "Odsunięcie od prawej krawędzi",
        "speedometer_options_offset_y": "Odsunięcie od dolnej krawędzi",
    },
    "nl": {
        "speedometer_options_header": "Snelheidsmeter",
        "speedometer_options_style": "Weergavestijl",
        "speedometer_options_style_analog": "Analoge wijzerplaat",
        "speedometer_options_style_numeric": "Numeriek paneel",
        "speedometer_options_mph": "Mijlen per uur (mph) gebruiken",
        "speedometer_options_car": "Tonen in auto (alleen buitenkaart)",
        "speedometer_options_scale": "HUD-grootte (%)",
        "speedometer_options_offset_x": "Afstand vanaf rechterrand",
        "speedometer_options_offset_y": "Afstand vanaf onderrand",
    },
    "tr": {
        "speedometer_options_header": "Hız göstergesi",
        "speedometer_options_style": "Görüntüleme stili",
        "speedometer_options_style_analog": "Analog kadran",
        "speedometer_options_style_numeric": "Sayısal panel",
        "speedometer_options_mph": "Mil/saat (mph) kullan",
        "speedometer_options_car": "Arabada göster (yalnızca dış harita)",
        "speedometer_options_scale": "HUD boyutu (%)",
        "speedometer_options_offset_x": "Sağ kenardan uzaklık",
        "speedometer_options_offset_y": "Alt kenardan uzaklık",
    },
    "ja": {
        "speedometer_options_header": "スピードメーター",
        "speedometer_options_style": "表示スタイル",
        "speedometer_options_style_analog": "アナログメーター",
        "speedometer_options_style_numeric": "デジタル表示",
        "speedometer_options_mph": "マイル/時 (mph) を使用",
        "speedometer_options_car": "車で表示（屋外マップのみ）",
        "speedometer_options_scale": "HUDサイズ (%)",
        "speedometer_options_offset_x": "右端からのオフセット",
        "speedometer_options_offset_y": "下端からのオフセット",
    },
    "ko": {
        "speedometer_options_header": "속도계",
        "speedometer_options_style": "표시 스타일",
        "speedometer_options_style_analog": "아날로그 다이얼",
        "speedometer_options_style_numeric": "숫자 패널",
        "speedometer_options_mph": "mph(마일/시) 사용",
        "speedometer_options_car": "차량에서 표시 (야외 지도만)",
        "speedometer_options_scale": "HUD 크기 (%)",
        "speedometer_options_offset_x": "오른쪽 가장자리 오프셋",
        "speedometer_options_offset_y": "아래쪽 가장자리 오프셋",
    },
    "zh-CN": {
        "speedometer_options_header": "车速表",
        "speedometer_options_style": "显示样式",
        "speedometer_options_style_analog": "模拟表盘",
        "speedometer_options_style_numeric": "数字面板",
        "speedometer_options_mph": "使用英里/小时 (mph)",
        "speedometer_options_car": "在车内显示（仅室外地图）",
        "speedometer_options_scale": "HUD 大小 (%)",
        "speedometer_options_offset_x": "距右边缘偏移",
        "speedometer_options_offset_y": "距底边缘偏移",
    },
    "zh-TW": {
        "speedometer_options_header": "車速表",
        "speedometer_options_style": "顯示樣式",
        "speedometer_options_style_analog": "類比錶盤",
        "speedometer_options_style_numeric": "數字面板",
        "speedometer_options_mph": "使用英里/小時 (mph)",
        "speedometer_options_car": "在車內顯示（僅室外地圖）",
        "speedometer_options_scale": "HUD 大小 (%)",
        "speedometer_options_offset_x": "距右邊緣偏移",
        "speedometer_options_offset_y": "距底邊緣偏移",
    },
    "cs": {
        "speedometer_options_header": "Tachometr",
        "speedometer_options_style": "Styl zobrazení",
        "speedometer_options_style_analog": "Analogový ciferník",
        "speedometer_options_style_numeric": "Číselný panel",
        "speedometer_options_mph": "Používat míle za hodinu (mph)",
        "speedometer_options_car": "Zobrazit v autě (pouze venkovní mapa)",
        "speedometer_options_scale": "Velikost HUD (%)",
        "speedometer_options_offset_x": "Odsazení od pravého okraje",
        "speedometer_options_offset_y": "Odsazení od spodního okraje",
    },
    "da": {
        "speedometer_options_header": "Speedometer",
        "speedometer_options_style": "Visningsstil",
        "speedometer_options_style_analog": "Analog urskive",
        "speedometer_options_style_numeric": "Numerisk panel",
        "speedometer_options_mph": "Brug miles i timen (mph)",
        "speedometer_options_car": "Vis i bil (kun udendørs kort)",
        "speedometer_options_scale": "HUD-størrelse (%)",
        "speedometer_options_offset_x": "Afstand fra højre kant",
        "speedometer_options_offset_y": "Afstand fra bundkant",
    },
    "fi": {
        "speedometer_options_header": "Nopeusmittari",
        "speedometer_options_style": "Näyttötyyli",
        "speedometer_options_style_analog": "Analoginen mittari",
        "speedometer_options_style_numeric": "Numeronäyttö",
        "speedometer_options_mph": "Käytä mailia tunnissa (mph)",
        "speedometer_options_car": "Näytä autossa (vain ulkokartta)",
        "speedometer_options_scale": "HUD-koko (%)",
        "speedometer_options_offset_x": "Siirtymä oikeasta reunasta",
        "speedometer_options_offset_y": "Siirtymä alareunasta",
    },
    "el": {
        "speedometer_options_header": "Ταχύμετρο",
        "speedometer_options_style": "Στυλ εμφάνισης",
        "speedometer_options_style_analog": "Αναλογικός δίσκος",
        "speedometer_options_style_numeric": "Αριθμητικός πίνακας",
        "speedometer_options_mph": "Χρήση μιλίων/ώρα (mph)",
        "speedometer_options_car": "Εμφάνιση σε αυτοκίνητο (μόνο εξωτερικός χάρτης)",
        "speedometer_options_scale": "Μέγεθος HUD (%)",
        "speedometer_options_offset_x": "Απόσταση από δεξί άκρο",
        "speedometer_options_offset_y": "Απόσταση από κάτω άκρο",
    },
    "hu": {
        "speedometer_options_header": "Sebességmérő",
        "speedometer_options_style": "Megjelenítési stílus",
        "speedometer_options_style_analog": "Analóg számlap",
        "speedometer_options_style_numeric": "Numerikus panel",
        "speedometer_options_mph": "Mérföld/óra (mph) használata",
        "speedometer_options_car": "Megjelenítés autóban (csak kültéri térkép)",
        "speedometer_options_scale": "HUD méret (%)",
        "speedometer_options_offset_x": "Eltolás a jobb széltől",
        "speedometer_options_offset_y": "Eltolás az alsó széltől",
    },
    "ro": {
        "speedometer_options_header": "Vitezometru",
        "speedometer_options_style": "Stil de afișare",
        "speedometer_options_style_analog": "Cadran analogic",
        "speedometer_options_style_numeric": "Panou numeric",
        "speedometer_options_mph": "Folosește mile pe oră (mph)",
        "speedometer_options_car": "Afișează în mașină (doar harta exterioară)",
        "speedometer_options_scale": "Dimensiune HUD (%)",
        "speedometer_options_offset_x": "Decalaj de la marginea dreaptă",
        "speedometer_options_offset_y": "Decalaj de la marginea de jos",
    },
    "uk": {
        "speedometer_options_header": "Спідометр",
        "speedometer_options_style": "Стиль відображення",
        "speedometer_options_style_analog": "Аналогова шкала",
        "speedometer_options_style_numeric": "Цифрова панель",
        "speedometer_options_mph": "Використовувати милі на годину (mph)",
        "speedometer_options_car": "Показувати в авто (лише зовнішня карта)",
        "speedometer_options_scale": "Розмір HUD (%)",
        "speedometer_options_offset_x": "Зміщення від правого краю",
        "speedometer_options_offset_y": "Зміщення від нижнього краю",
    },
    "lt": {
        "speedometer_options_header": "Spidometras",
        "speedometer_options_style": "Rodymo stilius",
        "speedometer_options_style_analog": "Analoginis ciferblatas",
        "speedometer_options_style_numeric": "Skaitmeninis skydelis",
        "speedometer_options_mph": "Naudoti mylias per valandą (mph)",
        "speedometer_options_car": "Rodyti automobilyje (tik lauko žemėlapis)",
        "speedometer_options_scale": "HUD dydis (%)",
        "speedometer_options_offset_x": "Poslinkis nuo dešinio krašto",
        "speedometer_options_offset_y": "Poslinkis nuo apatinio krašto",
    },
}


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    en_keys = list(LOCALES["en"].keys())

    for locale, strings in LOCALES.items():
        if list(strings.keys()) != en_keys:
            missing = set(en_keys) - set(strings)
            extra = set(strings) - set(en_keys)
            raise SystemExit(f"{locale}: key mismatch missing={missing} extra={extra}")

        path = OUT / f"{locale}.json"
        with path.open("w", encoding="utf-8", newline="\n") as f:
            json.dump(strings, f, ensure_ascii=False, indent=2)
            f.write("\n")
        print(f"wrote {path.name}")

    print(f"done: {len(LOCALES)} locales, {len(en_keys)} keys each")


if __name__ == "__main__":
    main()
