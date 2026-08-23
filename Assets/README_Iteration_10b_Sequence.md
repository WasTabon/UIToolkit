# UITweenKit — Iteration 1.0b (sequence + global control + base shortcuts)

## 1. Что было добавлено
Переписанный `Sequence` под новое ядро (`Append/Join/Insert/Prepend/AppendInterval/AppendCallback/SetLoops/OnStart/OnUpdate/OnComplete`, фабрика `UITween.Sequence()`), глобальное управление (`UITween.Kill(id)/Kill(target)/KillAll/PauseAll/ResumeAll/CompleteAll`) и базовые шорткаты на `VisualElement` под имена API-спеки. Плюс **исправлен баг `From start` из 1.0a**.

## 2. Что изменилось с прошлой версии (1.0a / 0.2.0)
- **Фикс `From`:** `From(value)` теперь применяет стартовое значение **в момент старта** твина — кадр №1 и `OnStart` видят правильное значение, без кадра со старым. В 1.0a `explicit From start` показывал 0.0 вместо 7.0 — теперь 7.0.
- Вернулись (переписанными под новое ядро): `Sequence`, шорткаты, демо `MenuDemo`. Папки `_disabled/` больше нет.
- `Sequence` теперь поддерживает `Insert(at, tween)`, `Prepend` (со сдвигом всего таймлайна вправо, как в DOTween), `SetLoops`, `OnStart/OnUpdate`.
- Так как `from` берётся в момент старта шага, `Join(...).From(40f)` больше **не** сдвигает элемент до того, как секвенс дойдёт до этого шага (фикс §8-семантики спеки).
- Базовые шорткаты: `TweenFade`, `TweenFadeIn`, `TweenFadeOut`, `TweenMove`, `TweenMoveX`, `TweenMoveY`, `TweenScale(uniform)`, `TweenScale(Vector2)`, `TweenRotate`, `TweenColor`, `TweenTextColor`.

## 3. Editor скрипты
Нет. Всё рантайм.

## 4. Как тестировать
Две сцены:

**A. Авто-тест (`Test10b`)** — строит UI кодом, `UIDocument` нужен, но UXML не требуется:
1. Замени папку `UITweenKit` в проекте на эту (удали старую целиком, положи новую — чтобы не осталось старых `.cs`).
2. Создай сцену, добавь GameObject с компонентом **`UIDocument`** (назначь любой `PanelSettings`), и повесь на него компонент **`Test10b`**.
3. Play. Затем **IL2CPP-билд** (Windows/Android) и запусти.

**B. Демо меню (`MenuDemo`)** — дословно как пример §12 спеки:
1. На GameObject с `UIDocument` назначь `Samples/MenuDemo/MenuDemo.uxml` как Source Asset.
2. Повесь компонент `MenuDemo`.
3. Play — панель и кнопки появляются секвенсом, кнопки реагируют на наведение.

## 5. Ожидаемый результат

**Test10b** (строки в левом верхнем углу + Console):
- `sequence built and playing` → коробка едет вправо и увеличивается (Append+Join), пауза, едет вниз; фон плавно меняет цвет (`Insert` на t=0); до всего этого — fade-in коробки (`Prepend`).
- `sequence start` / `sequence OnComplete` / `sequence complete` — колбэки секвенса в правильном порядке.
- На 4-й секунде: `killed groupA by id` — два твина с id `"groupA"` убиты разом, `"groupB"` жив (глобальный `Kill(id)`).
- На 6-й: `shortcut sweep` — коробка краснеет и поворачивается (базовые шорткаты).
- На 8-й: `KillAll issued` — всё остановлено.

**MenuDemo:** панель выезжает снизу с прозрачностью 0→1, кнопки по очереди въезжают слева, на hover слегка увеличиваются. В Console — `[MenuDemo] menu ready`.

## 6. Как это проверялось на моей стороне
Кроме ручной вычитки — **скомпилировано C#-компилятором** (mono mcs) против стабов Unity API: рантайм-библиотека, демо и тест собираются без ошибок. Дополнительно прогнан **поведенческий тест математики твина** (8/8 passed): линейный лерп, autokill, from-at-start (5, не 999), relative (20+5=25), и **фикс From** (старт=7.0). Это не заменяет твой IL2CPP-билд (стабы — не настоящий Unity), но снимает класс ошибок «не компилируется» и «неверная математика» до тебя.

## 7. Известные ограничения текущей итерации
- Шорткатов пока **базовый набор** (fade/move/scale/rotate/color). Полное покрытие (`Left/Top/Right/Bottom`, `Size`, `Margin/Padding/Border*`) — Итерация 1.2.
- Juice-хелперы: пока только `TweenFadeIn/FadeOut` (нужны для §12). Shake/Punch/Pop/Slide/Pulse/Flash/Typewriter — Итерация 1.3.
- Easing — пока набор из 0.1 (Linear, Quad, Cubic, Sine, OutBack, OutElastic, OutBounce). Полный Penner — Итерация 1.1.
- `Sequence`: `_lastStepStart` после `Insert(at,...)` указывает на вставленный шаг — то есть `Join` сразу после `Insert` пристыкуется к вставленному. Это ожидаемо, но держи в голове при сложных комбинациях `Insert`+`Join`.
- `From(object)` на голом `UITween.To` по-прежнему требует точного типа (`From(7f)`, не `From(7)`). Шорткаты на `float`-свойствах принимают `float`, так что у юзера через шорткаты проблемы нет.
- Зацикленный `Sequence` (`SetLoops != 1`): шаги не автокиллятся (чтобы переигрываться) и живут, пока секвенс не убьют (`seq.Kill()`); бесконечных лупов как одиночных шагов внутри секвенса по-прежнему избегать.

## 8. Что будет в следующей итерации
1.1 — полный easing-набор Penner (In/Out/InOut для Quad/Cubic/Quart/Quint/Sine/Expo/Circ/Back/Elastic/Bounce) + демо-сетка квадратов для визуальной проверки всех кривых.
