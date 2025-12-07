using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Dispatching; // Pour IDispatcherTimer
using System;

namespace ScoreDesMatchs.ViewModels
{
    // =========================================================
    // 1. CLASSE DE DONNÉES (Anciennement Modèle)
    // =========================================================
    public class MatchScore
    {
        public string EquipeA { get; set; }
        public string EquipeB { get; set; }
        public int ScoreA { get; set; }
        public int ScoreB { get; set; }
    }

    // =========================================================
    // 2. VIEWMODEL (Logique de l'application)
    // =========================================================
    public partial class MatchViewModel : ObservableObject
    {
        private List<MatchScore> AllMatches { get; set; }
        private int matchIndex = 0;
        private IDispatcherTimer timer;

        [ObservableProperty]
        private MatchScore currentMatch;

        // Propriété calculée pour le résultat du match
        public string MatchResult => CurrentMatch != null
            ? $"{CurrentMatch.EquipeA} {CurrentMatch.ScoreA} - {CurrentMatch.ScoreB} {CurrentMatch.EquipeB}"
            : "Chargement...";

        public MatchViewModel()
        {
            InitializeMatchData();
            StartMatchDisplayTimer();
            // Afficher le premier match immédiatement
            UpdateCurrentMatch();
        }

        private void InitializeMatchData()
        {
            // Initialisation de la liste des matchs
            AllMatches = new List<MatchScore>
            {
                new MatchScore { EquipeA = "EST", EquipeB = "CA", ScoreA = 2, ScoreB = 1 },
                new MatchScore { EquipeA = "CSS", EquipeB = "ESS", ScoreA = 0, ScoreB = 3 },
                new MatchScore { EquipeA = "USM", EquipeB = "ST", ScoreA = 1, ScoreB = 1 }, // Nul
                new MatchScore { EquipeA = "RCA", EquipeB = "FUS", ScoreA = 4, ScoreB = 2 },
            };
        }

        private void StartMatchDisplayTimer()
        {
            // Création et démarrage du timer pour la rotation toutes les 2 secondes
            timer = Microsoft.Maui.Controls.Application.Current.Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, e) => UpdateCurrentMatch();
            timer.Start();
        }

        private void UpdateCurrentMatch()
        {
            if (AllMatches != null && AllMatches.Any())
            {
                CurrentMatch = AllMatches[matchIndex];

                // Forcer la mise à jour des propriétés qui dépendent de CurrentMatch
                OnPropertyChanged(nameof(MatchResult));

                // Passer au match suivant, en bouclant
                matchIndex = (matchIndex + 1) % AllMatches.Count;
            }
        }
    }
}