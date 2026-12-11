//==========================================( Neverway 2027 )=========================================================//
// Author
//  Liz M.
//
// Contributors
//
//
// Description
//
//====================================================================================================================//

using System;
using UnityEngine;
using UnityEngine.UI;

namespace RivenFramework
{
    public class WB_Settings : MonoBehaviour
    {
        #region====================================( Variables )======================================================//
        #region----------------( Inspector )--------------------------------------------------------------------------//
            [SerializeField] private Button buttonBack,
                buttonApply,
                buttonReset,
                buttonGraphics,
                buttonAudio,
                buttonControls,
                buttonGameplay;
            [SerializeField] private GameObject graphicsWidget, audioWidget, controlsWidget, gameplayWidget;
        #endregion

        #region----------------( Reference )--------------------------------------------------------------------------//
            private GI_WidgetManager widgetManager;
        #endregion

        #region----------------( External )---------------------------------------------------------------------------//
        #endregion

        #region----------------( Internal )---------------------------------------------------------------------------//
            private ApplicationSettings applicationSettings;
        #endregion
        #endregion


        #region====================================( Functions )======================================================//
        #region----------------( Inherited )--------------------------------------------------------------------------//
            private void Start()
            {
                widgetManager = GameInstance.Get<GI_WidgetManager>();
                applicationSettings = FindObjectOfType<ApplicationSettings>();
                //applicationSettings.LoadSettings();
                buttonBack.onClick.AddListener(delegate { OnClick("buttonBack"); });
                buttonApply.onClick.AddListener(delegate { OnClick("buttonApply"); });
                buttonReset.onClick.AddListener(delegate { OnClick("buttonReset"); });
                buttonGraphics.onClick.AddListener(delegate { OnClick("buttonGraphics"); });
                buttonAudio.onClick.AddListener(delegate { OnClick("buttonAudio"); });
                buttonControls.onClick.AddListener(delegate { OnClick("buttonControls"); });
                buttonGameplay.onClick.AddListener(delegate { OnClick("buttonGameplay"); });
                Init();
            }

            private void OnDestroy()
            {
                RemoveSubwidgets();
            }
        #endregion

        #region----------------( External )---------------------------------------------------------------------------//
            [Tooltip("Call this to add the first setting sub-widget")]
            public void Init()
            {
                RemoveSubwidgets();
                widgetManager.AddWidget(graphicsWidget);
            }

            public void RemoveSubwidgets(int _keepIndex = -1)
            {
                if (_keepIndex != 0) Destroy(widgetManager.GetExistingWidget("WB_Settings_Graphics"));
                if (_keepIndex != 1) Destroy(widgetManager.GetExistingWidget("WB_Settings_Audio"));
                if (_keepIndex != 2) Destroy(widgetManager.GetExistingWidget("WB_Settings_Controls"));
                if (_keepIndex != 3) Destroy(widgetManager.GetExistingWidget("WB_Settings_Gameplay"));
            }
        #endregion

        #region----------------( Internal )---------------------------------------------------------------------------//
            private void OnClick(string button)
            {
                switch (button)
                {
                    case "buttonBack":
                        //if (!gameInstance) gameInstance = FindObjectOfType<GameInstance>();
                        //gameInstance.UI_ShowTitle();
                        RemoveSubwidgets();
                        Destroy(gameObject);
                        break;
                    case "buttonApply":
                        applicationSettings.ApplySettings();
                        break;
                    case "buttonReset":
                        applicationSettings.ResetSettings();
                        break;
                    case "buttonGraphics":
                        if (!widgetManager) widgetManager = GameInstance.Get<GI_WidgetManager>();
                        RemoveSubwidgets(0);
                        widgetManager.AddWidget(graphicsWidget);
                        break;
                    case "buttonAudio":
                        if (!widgetManager) widgetManager = GameInstance.Get<GI_WidgetManager>();
                        RemoveSubwidgets(1);
                        widgetManager.AddWidget(audioWidget);
                        break;
                    case "buttonControls":
                        if (!widgetManager) widgetManager = GameInstance.Get<GI_WidgetManager>();
                        RemoveSubwidgets(2);
                        widgetManager.AddWidget(controlsWidget);
                        break;
                    case "buttonGameplay":
                        if (!widgetManager) widgetManager = GameInstance.Get<GI_WidgetManager>();
                        RemoveSubwidgets(3);
                        widgetManager.AddWidget(gameplayWidget);
                        break;
                }
            }
        #endregion
        #endregion
    }
}
