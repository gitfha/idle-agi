using System;
using IdleAGI.Core.Minigames;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The "pick the better answer" overlay. Runs a <see cref="PreferenceGame"/>: after each pick it
    /// briefly marks the better answer (with the lesson after a miss), then moves on. The round clock
    /// stops during that pause. Raises <see cref="Finished"/> once, with the game, when the last round ends.
    /// </summary>
    public sealed class MinigameView
    {
        private const float RightPauseSeconds = 0.7f;
        private const float WrongPauseSeconds = 1.8f;

        private readonly VisualElement _overlay;
        private readonly Label _round;
        private readonly VisualElement _timerFill;
        private readonly Label _prompt;
        private readonly Button _left;
        private readonly Button _right;
        private readonly Label _feedback;
        private readonly Label _result;
        private readonly Button _close;

        private PreferenceGame _game;
        private float _pause;
        private bool _finishedRaised;

        public MinigameView(VisualElement root)
        {
            _overlay = root.Q<VisualElement>("minigame-overlay");
            _round = root.Q<Label>("mg-round");
            _timerFill = root.Q<VisualElement>("mg-timer-fill");
            _prompt = root.Q<Label>("mg-prompt");
            _left = root.Q<Button>("mg-left");
            _right = root.Q<Button>("mg-right");
            _feedback = root.Q<Label>("mg-feedback");
            _result = root.Q<Label>("mg-result");
            _close = root.Q<Button>("mg-close");
            _left.clicked += () => Pick(true);
            _right.clicked += () => Pick(false);
            _close.clicked += Hide;
        }

        /// <summary>The player picked an answer: true if it was the better one.</summary>
        public event Action<bool> Picked;

        public event Action<PreferenceGame> Finished;

        public bool IsOpen => _game != null;

        public void Show(PreferenceGame game)
        {
            _game = game;
            _pause = 0f;
            _finishedRaised = false;
            _result.text = string.Empty;
            _result.AddToClassList("hidden");
            _close.AddToClassList("hidden");
            _left.RemoveFromClassList("hidden");
            _right.RemoveFromClassList("hidden");
            _overlay.RemoveFromClassList("hidden");
            ShowRound();
        }

        /// <summary>Shows the final result text under the summary (set by the presenter after applying the reward).</summary>
        public void ShowResult(string text)
        {
            _result.text = text;
            _result.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            _game = null;
            _overlay.AddToClassList("hidden");
        }

        public void Update(float deltaTime)
        {
            if (_game == null || _finishedRaised)
            {
                return;
            }

            if (_pause > 0f)
            {
                _pause -= deltaTime;
                if (_pause <= 0f)
                {
                    ShowRound();
                }

                return;
            }

            bool goodIsLeft = _game.GoodIsLeft;
            if (_game.Tick(deltaTime))
            {
                MarkAnswers(goodIsLeft);
                ShowFeedback(false, "Too slow!", null);
                Picked?.Invoke(false);
                return;
            }

            _timerFill.style.width = Length.Percent((float)(_game.TimeShare * 100d));
        }

        private void Pick(bool left)
        {
            if (_game == null || _pause > 0f || _game.IsFinished)
            {
                return;
            }

            bool goodIsLeft = _game.GoodIsLeft;
            string lesson = _game.Current.Lesson;
            bool correct = _game.Answer(left);
            MarkAnswers(goodIsLeft);
            ShowFeedback(correct, correct ? "Good pick!" : "The other one was better.", correct ? null : lesson);
            Picked?.Invoke(correct);
        }

        private void ShowFeedback(bool correct, string headline, string lesson)
        {
            _feedback.text = string.IsNullOrEmpty(lesson) ? headline : headline + " " + lesson;
            _feedback.EnableInClassList("mg-feedback--right", correct);
            _feedback.EnableInClassList("mg-feedback--wrong", !correct);
            _pause = correct ? RightPauseSeconds : WrongPauseSeconds;
        }

        private void MarkAnswers(bool goodIsLeft)
        {
            _left.EnableInClassList("mg-answer--good", goodIsLeft);
            _right.EnableInClassList("mg-answer--good", !goodIsLeft);
        }

        private void ShowRound()
        {
            _left.RemoveFromClassList("mg-answer--good");
            _right.RemoveFromClassList("mg-answer--good");
            _feedback.text = string.Empty;
            _feedback.RemoveFromClassList("mg-feedback--right");
            _feedback.RemoveFromClassList("mg-feedback--wrong");

            if (_game.IsFinished)
            {
                _finishedRaised = true;
                _round.text = "Done";
                _prompt.text = "You rated " + _game.Rounds + " answers.";
                _left.AddToClassList("hidden");
                _right.AddToClassList("hidden");
                _timerFill.style.width = Length.Percent(0f);
                _close.RemoveFromClassList("hidden");
                Finished?.Invoke(_game);
                return;
            }

            _round.text = IdleAGI.Core.Presentation.TrainingText.Round(_game.RoundIndex, _game.Rounds);
            _prompt.text = _game.Current.Prompt;
            _left.text = _game.LeftAnswer;
            _right.text = _game.RightAnswer;
            _timerFill.style.width = Length.Percent(100f);
        }
    }
}
