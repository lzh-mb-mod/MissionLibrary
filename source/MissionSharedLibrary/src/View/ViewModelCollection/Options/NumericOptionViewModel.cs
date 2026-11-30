using System;
using MissionLibrary.View;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions;

namespace MissionSharedLibrary.View.ViewModelCollection.Options
{
    public class NumericOptionViewModel : OptionViewModel, IOption
    {
        private readonly Func<float> _getValue;
        private readonly Action<float> _setValue;
        private float _min;
        private float _max;
        private bool _isDiscrete;
        private bool _updateContinuously;
        private readonly bool _previewUntilRelease;
        private float _previewValue;
        private bool _previewDirty;


        [DataSourceProperty]
        public float Min
        {
            get => _min;
            set
            {
                _min = value;
                OnPropertyChangedWithValue(value, nameof(Min));
            }
        }

        [DataSourceProperty]
        public float Max
        {
            get => _max;
            set
            {
                _max = value;
                OnPropertyChangedWithValue(value, nameof(Max));
            }
        }

        [DataSourceProperty]
        public float OptionValue
        {
            get => _previewUntilRelease ? _previewValue : _getValue();
            set
            {
                if (_previewUntilRelease)
                {
                    if (float.IsNaN(value) || float.IsInfinity(value)) return;
                    _previewValue = Math.Max(Min, Math.Min(Max, value));
                    _previewDirty = _previewValue != _getValue();
                }
                else _setValue(value);
                OnPropertyChangedWithValue(OptionValue, nameof(OptionValue));
                OnPropertyChanged(nameof(OptionValueAsString));
            }
        }

        [DataSourceProperty]
        public bool IsDiscrete
        {
            get => _isDiscrete;
            set
            {
                if (value == _isDiscrete)
                    return;
                _isDiscrete = value;
                OnPropertyChangedWithValue(value, nameof(IsDiscrete));
            }
        }

        [DataSourceProperty]
        public bool UpdateContinuously
        {
            get => _updateContinuously;
            set
            {
                if (value == _updateContinuously)
                    return;
                _updateContinuously = value;
                OnPropertyChangedWithValue(value, nameof(UpdateContinuously));
            }
        }

        [DataSourceProperty]
        public string OptionValueAsString => !IsDiscrete ? OptionValue.ToString("F") : ((int)OptionValue).ToString();

        // Keep the existing constructor for modules already built against this library.
        public NumericOptionViewModel(TextObject name, TextObject description, Func<float> getValue,
            Action<float> setValue, float min, float max, bool isDiscrete, bool updateContinuously)
            : this(name, description, getValue, setValue, min, max, isDiscrete, updateContinuously, false)
        { }

        public NumericOptionViewModel(TextObject name, TextObject description, Func<float> getValue,
            Action<float> setValue, float min, float max, bool isDiscrete, bool updateContinuously, bool previewUntilRelease)
            : base(name, description, OptionsVM.OptionsDataType.NumericOption)
        {
            _getValue = getValue;
            _setValue = setValue;
            Min = min;
            Max = max;
            IsDiscrete = isDiscrete;
            _previewUntilRelease = previewUntilRelease;
            _previewValue = _getValue();
            UpdateContinuously = updateContinuously || previewUntilRelease;
        }

        public override void RefreshValues()
        {
            base.RefreshValues();

            if (_previewUntilRelease)
            {
                _previewValue = _getValue();
                _previewDirty = false;
                NotifyValue();
            }
            else OptionValue = _getValue();
        }

        // The versioned slider template invokes this command on release.
        public void ExecuteCommitPreview()
        {
            if (!_previewUntilRelease || !_previewDirty) return;
            _setValue(_previewValue);
            _previewValue = _getValue();
            _previewDirty = false;
            NotifyValue();
        }

        private void NotifyValue()
        {
            OnPropertyChangedWithValue(OptionValue, nameof(OptionValue));
            OnPropertyChanged(nameof(OptionValueAsString));
        }

        public ViewModel GetViewModel()
        {
            return this;
        }

        public void Commit()
        { }

        public void Cancel()
        {
            if (_previewUntilRelease) RefreshValues();
        }
    }
}
