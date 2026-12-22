# Kotbuz Industries · Space Engineers

Скрипты для программируемых блоков (ПБ) в Space Engineers. Выбери проект в таблице, открой его папку и прочитай короткую инструкцию. Прямая ссылка на исходник находится в столбце «Код».

[Установка](#установка) · [Обновление](#обновление) · [Каталог и связи](PROJECTS.md) · [Моды](Docs/KBI_Mods_Guide.md) · [Изменения](CHANGELOG.md)

## Установка

1. В настройках мира разреши внутриигровые скрипты. Для каждого файла C# выдели отдельный ПБ. Не все перечисленные моды нужны каждому проекту.
2. Прочитай заголовок скрипта. Задай имена блоков и групп с точным написанием. Для первой проверки автоматики используй копию мира.
3. Открой файл `.cs` локально в текстовом редакторе или на GitHub кнопкой **Raw**. Скопируй весь текст в редактор ПБ вместо шаблона, проверь компиляцию и сохрани.
4. Заполни Custom Data на том блоке, который указан в инструкции. Файлы HTML открываются локально в браузере. Для редакторов экранов скопируй получившийся раздел настроек на нужный экран.
5. Проверь показания в терминале и выполни пробную команду из инструкции проекта до запуска автоматического режима.

## Проекты

### Производство и запасы

| Проект | Код | Версия | Назначение |
|---|---|---|---|
| [Universal Dashboard](Production/Dashboard/) | [C#](Production/Dashboard/KBI_Dashboard.cs) | 1.3.2 | Запасы, цели, энергия и графики на настраиваемых экранах |
| [Auto Craft](Production/AutoCraft/) | [C#](Production/AutoCraft/KBI_AutoCraft.cs) | 1.0.0 | Пополнение резерва компонентов с учётом очередей сборщиков |
| [Resource Dashboard](Production/ResourceDashboard/) | [C#](Production/ResourceDashboard/KBI_ResourceDashboard.cs) | 1.1.0 | Запасы, газ и заполненность контейнеров по колонкам |

### Энергетика базы

| Проект | Код | Версия | Назначение |
|---|---|---|---|
| [Energy Monitor](Energy/EnergyMonitor/) | [C#](Energy/EnergyMonitor/KBI_EnergyMonitor.cs) | 1.0.0 | Потребление по системам, история нагрузки и прогноз заряда |
| [Energy Dashboard](Energy/EnergyDashboard/) | [C#](Energy/EnergyDashboard/KBI_EnergyDashboard.cs) | 2.1.0 | Виджеты мощности и заряда для LCD и кабин |
| [Hydrogen Control](Energy/HydrogenControl/) | [C#](Energy/HydrogenControl/KBI_HydrogenControl.cs) | 1.0.0 | Запуск водородных двигателей по заряду аккумуляторов |

### Добыча и механика

| Проект | Код | Версия | Назначение |
|---|---|---|---|
| [Drilling System](Mining/DrillingSystem/) | [C#](Mining/DrillingSystem/KBI_DrillingSystem.cs) | 1.5.0 | Стационарная буровая установка с картой и защитами |

### Полёт, посадка и приборы

| Проект | Код | Версия | Назначение |
|---|---|---|---|
| [Navigation](Navigation/Navigation/) | [C#](Navigation/Navigation/KBI_Navigation.cs) | 1.2.0 | Перелёт, общие метки, диагностика, пауза и удержание |
| [Navigation Server](Navigation/Navigation/) | [C#](Navigation/Navigation/KBI_NavigationServer.cs) | 1.1.1 | Общий каталог меток и обмен с кораблями |
| [AutoDock](Navigation/AutoDock/) | [C#](Navigation/AutoDock/KBI_AutoDock.cs) | 2.2.0 | Автоматическая стыковка и взлёт |
| [Navigation Center](Navigation/NavigationCenter/) | [C#](Navigation/NavigationCenter/KBI_NavigationCenter.cs) | 1.1.0 | Управление метками и площадками с дисплеев базы |
| [Landing Control](Navigation/LandingControl/) | [C#](Navigation/LandingControl/KBI_LandingControl.cs) | 1.4.0 | Бронирование неподвижных посадочных площадок |
| [Mining Dashboard](Navigation/MiningDashboard/) | [C#](Navigation/MiningDashboard/KBI_MiningDashboard.cs) | 1.3.0 | Приборы бурового корабля и меню навигации |
| [Lift Monitor](Navigation/Lift/) | [C#](Navigation/Lift/KBI_Lift.cs) | 1.0.0 | Оценка запаса подъёмной тяги и подбор двигателей |

### Диагностика

| Проект | Код | Версия | Назначение |
|---|---|---|---|
| [Ore Survey](Diagnostics/OreSurvey/) | [C#](Diagnostics/OreSurvey/KBI_OreSurvey.cs) | 1.0.0 | Проверка результатов поиска руды в двух API |
| [Projector Probe](Diagnostics/ProjectorProbe/) | [C#](Diagnostics/ProjectorProbe/KBI_ProjectorProbe.cs) | 1.0.0 | Проверка проекции и недостающих компонентов каркаса |

## Обновление

После публикации владелец передаёт ссылку на репозиторий. Для закрытого репозитория понадобится доступ. Ветка с актуальными опубликованными версиями — `main`.

### GitHub Desktop

1. При первом запуске выбери **File → Clone repository → URL**, вставь адрес репозитория и выбери папку.
2. Для обновления выбери репозиторий и ветку `main`. Нажми **Fetch origin**, затем **Pull origin**, если появились новые коммиты.
3. Открой папку через **Repository → Show in Explorer**. Сверь версию в заголовке нужного файла с кодом в игре.

### Git в терминале

Для первой загрузки замени `<URL>` ссылкой на репозиторий и выполни `git clone <URL> Space-Engineers`. Для следующих обновлений открой терминал в папке клона на ветке `main`.

```sh
git status
git pull --ff-only
```

Если есть собственные изменения, сохрани их отдельно перед обновлением. При расхождении истории `--ff-only` остановит обновление без автоматического слияния.

**Git обновляет файлы на компьютере.** Чтобы обновить ПБ в сохранённом мире, останови механизмы или припаркуй корабль, сохрани настройки и резервную копию мира, затем замени код в существующем ПБ. Сверь совместимые версии по [каталогу](PROJECTS.md). Локальные изменения автора станут доступны после отправки коммитов на GitHub.
