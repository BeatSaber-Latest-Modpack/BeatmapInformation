using BeatmapInformation.Configuration;
using BeatmapInformation.Models;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.Components.Settings;
using BeatSaberMarkupLanguage.GameplaySetup;
using BeatSaberMarkupLanguage.Parser;
using BeatSaberMarkupLanguage.ViewControllers;
using HMUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Zenject;

namespace BeatmapInformation.Views
{
    [HotReload]
    internal class SettingTabViewController : BSMLAutomaticViewController, IInitializable
    {
        [Inject]
        public void Constractor(ProfileManager profileManager)
        {
            this._profileManager = profileManager;
        }

        private ProfileManager _profileManager;

        public string ResourceName => string.Join(".", this.GetType().Namespace, this.GetType().Name);
        

        /// <summary>説明 を取得、設定</summary>
        private List<object> _profiles = new List<object>();
        /// <summary>説明 を取得、設定</summary>
        [UIValue("profiles")]
        public List<object> Profiles
        {
            get => this._profiles ?? (this._profiles = new List<object>());

            set => this.SetProperty(ref this._profiles, value);
        }

        [UIComponent("profiles-list")]
        private CustomCellListTableData _profileTableData;

        [UIParams]
        private BSMLParserParams _parserParams;

        [UIComponent("profile-dropdown")]
        private DropDownListSetting _profileDropdown;

        /// <summary>設定画面で編集中のプロファイル</summary>
        private ProfileEntity _editingProfile;

        [UIValue("profile-names")]
        public List<object> ProfileNames => this._profileManager.Profiles.Values
            .Select(p => (object)Path.GetFileNameWithoutExtension(p.FilePath))
            .OrderBy(n => n)
            .DefaultIfEmpty("")
            .ToList();

        /// <summary>ドロップダウンで選択中のプロファイル名</summary>
        private string _selectedProfileName;
        [UIValue("selected-profile-name")]
        public string SelectedProfileName
        {
            get => this._selectedProfileName ?? (this._selectedProfileName = this.ProfileNames.First() as string);

            set => this._selectedProfileName = value;
        }

        [UIValue("editing-profile-name")]
        public string EditingProfileName => this._editingProfile == null ? "" : Path.GetFileNameWithoutExtension(this._editingProfile.FilePath);

        [UIValue("screen-pos-x")]
        public float ScreenPosX { get => this.GetValue(p => p.ScreenPosX); set => this.SetValue(p => p.ScreenPosX = value); }
        [UIValue("screen-pos-y")]
        public float ScreenPosY { get => this.GetValue(p => p.ScreenPosY); set => this.SetValue(p => p.ScreenPosY = value); }
        [UIValue("screen-pos-z")]
        public float ScreenPosZ { get => this.GetValue(p => p.ScreenPosZ); set => this.SetValue(p => p.ScreenPosZ = value); }

        [UIValue("song-name-font-size")]
        public float SongNameFontSize { get => this.GetValue(p => p.SongNameFontSize); set => this.SetValue(p => p.SongNameFontSize = value); }
        [UIValue("song-sub-name-font-size")]
        public float SongSubNameFontSize { get => this.GetValue(p => p.SongSubNameFontSize); set => this.SetValue(p => p.SongSubNameFontSize = value); }
        [UIValue("song-artist-font-size")]
        public float SongArtistFontSize { get => this.GetValue(p => p.SongArtistFontSize); set => this.SetValue(p => p.SongArtistFontSize = value); }
        [UIValue("song-author-font-size")]
        public float SongAuthorNameFontSize { get => this.GetValue(p => p.SongAuthorNameFontSize); set => this.SetValue(p => p.SongAuthorNameFontSize = value); }
        [UIValue("difficulity-font-size")]
        public float DifficulityLabelFontSize { get => this.GetValue(p => p.DifficulityLabelFontSize); set => this.SetValue(p => p.DifficulityLabelFontSize = value); }
        [UIValue("song-key-font-size")]
        public float SongKeyFontSize { get => this.GetValue(p => p.SongKeyFontSize); set => this.SetValue(p => p.SongKeyFontSize = value); }
        [UIValue("songtime-font-size")]
        public float SongTimeTextFontSize { get => this.GetValue(p => p.SongTimeTextFontSize); set => this.SetValue(p => p.SongTimeTextFontSize = value); }
        [UIValue("combo-font-size")]
        public float ComboFontSize { get => this.GetValue(p => p.ComboFontSize); set => this.SetValue(p => p.ComboFontSize = value); }
        [UIValue("score-font-size")]
        public float ScoreFontSize { get => this.GetValue(p => p.ScoreFontSize); set => this.SetValue(p => p.ScoreFontSize = value); }
        [UIValue("acc-font-size")]
        public float AccFontSize { get => this.GetValue(p => p.AccFontSize); set => this.SetValue(p => p.AccFontSize = value); }
        [UIValue("rank-font-size")]
        public float RankFontSize { get => this.GetValue(p => p.RankFontSize); set => this.SetValue(p => p.RankFontSize = value); }

        [UIValue("sub-text-spacing")]
        public float SubTextSpacing { get => this.GetValue(p => p.SubTextSpacing); set => this.SetValue(p => p.SubTextSpacing = value); }

        [UIValue("song-name-line-spacing")]
        public float SongNameLineSpacing { get => this.GetValue(p => p.SongNameLineSpacing); set => this.SetValue(p => p.SongNameLineSpacing = value); }

        [UIValue("song-name-width")]
        public float SongNameWidth { get => this.GetValue(p => p.SongNameWidth); set => this.SetValue(p => p.SongNameWidth = value); }

        [UIValue("cover-alpha")]
        public float CoverAlpha { get => this.GetValue(p => p.CoverAlpha); set => this.SetValue(p => p.CoverAlpha = value); }

        [UIValue("combo-visible")]
        public bool ComboVisible { get => this.GetValue(p => p.ComboVisible); set => this.SetValue(p => p.ComboVisible = value); }
        [UIValue("score-visible")]
        public bool ScoreVisible { get => this.GetValue(p => p.ScoreVisible); set => this.SetValue(p => p.ScoreVisible = value); }
        [UIValue("acc-visible")]
        public bool AccVisible { get => this.GetValue(p => p.AccVisible); set => this.SetValue(p => p.AccVisible = value); }
        [UIValue("rank-visible")]
        public bool RankVisible { get => this.GetValue(p => p.RankVisible); set => this.SetValue(p => p.RankVisible = value); }
        [UIValue("cover-visible")]
        public bool CoverVisible { get => this.GetValue(p => p.CoverVisible); set => this.SetValue(p => p.CoverVisible = value); }
        [UIValue("songtime-visible")]
        public bool SongTimerVisible { get => this.GetValue(p => p.SongTimerVisible); set => this.SetValue(p => p.SongTimerVisible = value); }
        [UIValue("difficulity-visible")]
        public bool DifficulityLabelVisible { get => this.GetValue(p => p.DifficulityLabelVisible); set => this.SetValue(p => p.DifficulityLabelVisible = value); }
        [UIValue("song-key-visible")]
        public bool SongKeyVisible { get => this.GetValue(p => p.SongKeyVisible); set => this.SetValue(p => p.SongKeyVisible = value); }
        [UIValue("audio-spectrum-visible")]
        public bool AudioSpectrumVisible { get => this.GetValue(p => p.AudioSpectrumVisible); set => this.SetValue(p => p.AudioSpectrumVisible = value); }

        [UIValue("song-name-color")]
        public Color SongNameColor { get => this.GetColor(p => p.SongNameColor); set => this.SetValue(p => p.SongNameColor = ToHex(value)); }
        [UIValue("song-sub-name-color")]
        public Color SongSubNameColor { get => this.GetColor(p => p.SongSubNameColor); set => this.SetValue(p => p.SongSubNameColor = ToHex(value)); }
        [UIValue("song-artist-color")]
        public Color SongArtistColor { get => this.GetColor(p => p.SongArtistColor); set => this.SetValue(p => p.SongArtistColor = ToHex(value)); }
        [UIValue("song-author-color")]
        public Color SongAuthorNameColor { get => this.GetColor(p => p.SongAuthorNameColor); set => this.SetValue(p => p.SongAuthorNameColor = ToHex(value)); }
        [UIValue("song-key-color")]
        public Color SongKeyColor { get => this.GetColor(p => p.SongKeyColor); set => this.SetValue(p => p.SongKeyColor = ToHex(value)); }
        [UIValue("difficulity-color")]
        public Color DifficurityColor { get => this.GetColor(p => p.DifficurityColor); set => this.SetValue(p => p.DifficurityColor = ToHex(value)); }
        [UIValue("difficulity-bg-color")]
        public Color DifficurityBackgroundColor { get => this.GetColor(p => p.DifficurityBackgroundColor); set => this.SetValue(p => p.DifficurityBackgroundColor = ToHex(value)); }
        [UIValue("songtime-text-color")]
        public Color SongTimeTextColor { get => this.GetColor(p => p.SongTimeTextColor); set => this.SetValue(p => p.SongTimeTextColor = ToHex(value)); }
        [UIValue("songtime-ring-color")]
        public Color SongTimeRingColor { get => this.GetColor(p => p.SongTimeRingColor); set => this.SetValue(p => p.SongTimeRingColor = ToHex(value)); }
        [UIValue("combo-color")]
        public Color ComboColor { get => this.GetColor(p => p.ComboColor); set => this.SetValue(p => p.ComboColor = ToHex(value)); }
        [UIValue("score-color")]
        public Color ScoreColor { get => this.GetColor(p => p.ScoreColor); set => this.SetValue(p => p.ScoreColor = ToHex(value)); }
        [UIValue("acc-color")]
        public Color AccColor { get => this.GetColor(p => p.AccColor); set => this.SetValue(p => p.AccColor = ToHex(value)); }
        [UIValue("rank-color")]
        public Color RankColor { get => this.GetColor(p => p.RankColor); set => this.SetValue(p => p.RankColor = ToHex(value)); }

        protected override void OnDestroy()
        {
            GameplaySetup.Instance.RemoveTab("Beatmap Information");
            base.OnDestroy();
        }

        public void Initialize()
        {
            GameplaySetup.Instance.AddTab("Beatmap Information", this.ResourceName, this);
        }

        [UIAction("#post-parse")]
        public void PostParse()
        {
            this.ReLoad();
        }

        [UIAction("reset-position")]
        private void ResetPositionAndRotation()
        {
            this.SetValue(p =>
            {
                p.ScreenPosX = 0f;
                p.ScreenPosY = 0.7f;
                p.ScreenPosZ = -1.1f;

                p.ScreenRotX = 0f;
                p.ScreenRotY = 0f;
                p.ScreenRotZ = 0f;
            });
            this._parserParams.EmitEvent("refresh-settings");
        }

        [UIAction("close-settings")]
        private void CloseSettings()
        {
            this._parserParams.EmitEvent("hide-settings");
            this._editingProfile = null;
        }

        [UIAction("edit-selected")]
        private void EditSelectedProfile()
        {
            var profile = this._profileManager.Profiles.Values.FirstOrDefault(p => Path.GetFileNameWithoutExtension(p.FilePath) == this.SelectedProfileName);
            if (profile != null) {
                this.ShowSettings(profile);
            }
        }

        private void ShowSettings(ProfileEntity profile)
        {
            this._editingProfile = profile;
            this.RaisePropertyChanged(nameof(this.EditingProfileName));
            this._parserParams.EmitEvent("refresh-settings");
            this._parserParams.EmitEvent("show-settings");
        }

        private T GetValue<T>(Func<ProfileEntity, T> getter)
        {
            return this._editingProfile == null ? default : getter(this._editingProfile);
        }

        private Color GetColor(Func<ProfileEntity, string> getter)
        {
            var hex = this.GetValue(getter);
            return ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.white;
        }

        private void SetValue(Action<ProfileEntity> setter)
        {
            if (this._editingProfile == null) {
                return;
            }
            setter(this._editingProfile);
            this._editingProfile.Save();
        }

        private static string ToHex(Color color)
        {
            return $"#{ColorUtility.ToHtmlStringRGBA(color)}";
        }

        [UIAction("reload")]
        public void ReLoad()
        {
            this.Load();
        }

        

        private void Load()
        {
            this.Profiles.Clear();
            foreach (var profile in this._profileManager.Profiles.Values) {
                var entity = new ProfileListEntity(profile);
                
                this.Profiles.Add(entity);
            }
            this._profileTableData.TableView.ReloadData();

            var names = this.ProfileNames;
            if (!names.Contains(this._selectedProfileName)) {
                this._selectedProfileName = names.First() as string;
            }
            this._profileDropdown.Values = names;
            this._profileDropdown.UpdateChoices();
            this._profileDropdown.ReceiveValue();
        }

        /// <summary>
        /// Checks if a property already matches a desired value. Sets the property and
        /// notifies listeners only when necessary.
        /// </summary>
        /// <typeparam name="T">Type of the property.</typeparam>
        /// <param name="storage">Reference to a property with both getter and setter.</param>
        /// <param name="value">Desired value for the property.</param>
        /// <param name="propertyName">Name of the property used to notify listeners. This
        /// value is optional and can be provided automatically when invoked from compilers that
        /// support CallerMemberName.</param>
        /// <returns>True if the value was changed, false if the existing value matched the
        /// desired value.</returns>
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(storage, value)) {
                return false;
            }

            storage = value;
            this.RaisePropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Raises this object's PropertyChanged event.
        /// </summary>
        /// <param name="propertyName">Name of the property used to notify listeners. This
        /// value is optional and can be provided automatically when invoked from compilers
        /// that support <see cref="CallerMemberNameAttribute"/>.</param>
        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.OnPropertyChanged(propertyName);
        }

        /// <summary>
        /// Raises this object's PropertyChanged event.
        /// </summary>
        /// <param name="args">The PropertyChangedEventArgs</param>
        protected virtual void OnPropertyChanged(string args)
        {
            this.NotifyPropertyChanged(args);
        }
    }
}