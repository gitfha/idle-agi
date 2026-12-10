using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Connects the views to the game. Views never talk to each other; they report player intent
    /// here, the presenter calls the simulation, then redraws.
    /// </summary>
    public sealed class MainScreenPresenter
    {
        private readonly GameBootstrap _game;
        private readonly UiPreferences _preferences;
        private readonly TopBarView _topBar;
        private readonly ModelView _model;
        private readonly ShopSheetView _sheet;
        private readonly TabBarView _tabs;
        private readonly OfflinePopupView _offlinePopup;
        private readonly MenuPopupView _menu;

        public MainScreenPresenter(GameBootstrap game, VisualElement root, UiPreferences preferences)
        {
            _game = game;
            _preferences = preferences;

            _topBar = new TopBarView(root);
            _model = new ModelView(root);
            _sheet = new ShopSheetView(root, game.Simulation.Content);
            _tabs = new TabBarView(root);
            _offlinePopup = new OfflinePopupView(root);
            _menu = new MenuPopupView(root);

            _model.Tapped += OnModelTapped;
            _sheet.BuyRequested += OnBuyRequested;
            _sheet.BuyModeChanged += OnBuyModeChanged;
            _tabs.TabSelected += OnTabSelected;
            _topBar.MenuRequested += () => _menu.Show(_preferences.Scientific);
            _offlinePopup.Collected += OnOfflineCollected;
            _menu.ScientificChanged += OnScientificChanged;
            _menu.DevGrantCompute += OnDevGrantCompute;
            _menu.DevSimulateAway += OnDevSimulateAway;
            _menu.DevReset += OnDevReset;

            OnTabSelected(ShopTab.Hardware);
        }

        private GameSimulation Sim => _game.Simulation;

        public void Refresh()
        {
            bool scientific = _preferences.Scientific;
            _topBar.Render(Sim, scientific);
            _model.Render(Sim, scientific);
            _sheet.Render(Sim, _preferences.BuyMode, scientific);

            if (_game.PendingOfflineReport.HasValue)
            {
                _offlinePopup.Show(_game.PendingOfflineReport.Value, scientific);
            }
        }

        private void OnModelTapped()
        {
            if (Sim.TryTap())
            {
                Refresh();
            }
        }

        private void OnBuyRequested(GeneratorDefinition generator)
        {
            int amount = Sim.ResolveBuyAmount(generator, _preferences.BuyMode);
            if (Sim.TryBuy(generator, amount))
            {
                Refresh();
            }
        }

        private void OnBuyModeChanged(BuyMode mode)
        {
            _preferences.BuyMode = mode;
            Refresh();
        }

        private void OnTabSelected(ShopTab tab)
        {
            _tabs.Select(tab);
            _sheet.ShowTab(tab);
            Refresh();
        }

        private void OnOfflineCollected()
        {
            _game.PendingOfflineReport = null;
            _offlinePopup.Hide();
        }

        private void OnScientificChanged(bool scientific)
        {
            _preferences.Scientific = scientific;
            Refresh();
        }

        private void OnDevGrantCompute()
        {
            Sim.Grant(Currency.Compute, Sim.State.Compute * 9d + 1000d);
            Refresh();
        }

        private void OnDevSimulateAway()
        {
            _game.PendingOfflineReport = Sim.ApplyOfflineProgress(3600d);
            _menu.Hide();
            Refresh();
        }

        private void OnDevReset()
        {
            _game.ResetProgress();
            _menu.Hide();
            _offlinePopup.Hide();
            Refresh();
        }
    }
}
