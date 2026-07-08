using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ProfileMod.Scripts
{
  public class MainMenuController : EditorOnlyBehaviour
  {
    public UIDocument document;
    public VisualElement MainMenuContainer;
    public VisualElement PagesContainer;
    public VisualTreeAsset profilesPageAsset;

    private void OnEnable()
    {
      document = GetComponent<UIDocument>();
      var root = document.rootVisualElement;

      MainMenuContainer = root.Q<VisualElement>("MainMenuContainer");
      PagesContainer = root.Q<VisualElement>("PagesContainer");

      // Загрузка ассета страницы профилей (путь может отличаться)
// #if UNITY_EDITOR
//       profilesPageAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/ProfilesPage.uxml");
// #else
//         _profilesPageAsset = Resources.Load<VisualTreeAsset>("ProfilesPage");
// #endif

      // Подписка на кнопку "Profiles"
      var profilesButton = root.Q<Button>("ProfilesButton");
      if (profilesButton != null)
        profilesButton.clicked += ShowProfilesPage;

      // Другие кнопки можно подписать аналогично
    }

    private void ShowProfilesPage()
    {
      // Скрываем главное меню
      MainMenuContainer.style.display = DisplayStyle.None;

      // Очищаем контейнер страниц и вставляем новую страницу
      PagesContainer.Clear();
      var pageInstance = profilesPageAsset.CloneTree();
      PagesContainer.Add(pageInstance);
      PagesContainer.style.display = DisplayStyle.Flex;

      // Инициализация страницы профилей
      InitializeProfilesPage(pageInstance);
    }

    private void InitializeProfilesPage(VisualElement page)
    {
      // Крестик закрытия
      var closeButton = page.Q<Button>("CloseButton");
      if (closeButton != null)
        closeButton.clicked += HideProfilesPage;

      // Список профилей
      var profilesList = page.Q<ScrollView>("ProfilesList");
      if (profilesList != null)
        PopulateProfilesList(profilesList);
    }

    private void PopulateProfilesList(ScrollView list)
    {
      list.Clear();

      // Пример данных — замените на свои
      string[] profileNames = new string[] { "Adventurer", "Mage", "Warrior", "Rogue" };

      foreach (string name in profileNames)
      {
        list.Add(CreateProfileItem(name));
      }

      // Кнопка добавления нового профиля
      list.Add(CreateAddProfileItem());
    }

    private VisualElement CreateProfileItem(string profileName)
    {
      var item = new VisualElement();
      item.AddToClassList("profile-item");

      var nameLabel = new Label(profileName);
      nameLabel.AddToClassList("profile-name");
      item.Add(nameLabel);

      var actions = new VisualElement();
      actions.AddToClassList("profile-actions");
      item.Add(actions);

      // Кнопка настроек (шестерёнка)
      var settingsBtn = new Button();
      settingsBtn.AddToClassList("icon-button");
      settingsBtn.text = "⚙";
      settingsBtn.clicked += () => OnProfileSettings(profileName);
      actions.Add(settingsBtn);

      // Кнопка Play (треугольник)
      var playBtn = new Button();
      playBtn.AddToClassList("icon-button");
      playBtn.text = "▶";
      playBtn.clicked += () => OnProfilePlay(profileName);
      actions.Add(playBtn);

      return item;
    }

    private VisualElement CreateAddProfileItem()
    {
      var item = new VisualElement();
      item.AddToClassList("add-profile-item");

      var label = new Label("+ Add Profile");
      label.AddToClassList("add-profile-label");
      item.Add(label);

      item.RegisterCallback<ClickEvent>(evt => OnAddProfile());
      return item;
    }

    private void OnProfileSettings(string profileName)
    {
      Debug.Log($"Open settings for {profileName}");
      // Здесь логика настроек профиля
    }

    private void OnProfilePlay(string profileName)
    {
      Debug.Log($"Play with {profileName}");
      // Запуск игры с выбранным профилем
    }

    private void OnAddProfile()
    {
      Debug.Log("Create new profile");
      // Открыть диалог создания профиля
    }

    private void HideProfilesPage()
    {
      PagesContainer.style.display = DisplayStyle.None;
      PagesContainer.Clear();
      MainMenuContainer.style.display = DisplayStyle.Flex;
    }
  }
}