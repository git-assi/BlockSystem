using BlockSystemLib.Model;
using BlockSystemLib.Model.Block;
using CanvasTest.Controls;
using CanvasTest.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace CanvasTest
{
    internal class Controller
    {
        public static void BerechnePositionen(BlockSegment blockSeg, int spalte, int ebene, List<AbschnittPosition> positionen)
        {
            if (positionen.Any(x => x.BlockSeg == blockSeg))
                return;

            positionen.Add(new AbschnittPosition
            {
                BlockSeg = blockSeg,
                Spalte = spalte,
                Ebene = ebene
            });

            if (blockSeg.BlocksNext.Count > 3)
            {
                throw new InvalidOperationException(
                    $"Abschnitt {blockSeg.Name} hat mehr als drei Nachfolger.");
            }

            for (int i = 0; i < blockSeg.BlocksNext.Count; i++)
            {
                int neueEbene = i switch
                {
                    0 => ebene,       // Mitte
                    1 => ebene + 1,   // unten
                    2 => ebene - 1,   // oben
                    _ => throw new InvalidOperationException()
                };

                BerechnePositionen(
                    blockSeg.BlocksNext[i],
                    spalte + 1,
                    neueEbene,
                    positionen);
            }
        }

        private static void SetzeVerbindung(TrackControlGeneric track, AbschnittPosition eigenePosition, AbschnittPosition anderePosition)
        {
            int deltaSpalte = anderePosition.Spalte - eigenePosition.Spalte;
            int deltaEbene = anderePosition.Ebene - eigenePosition.Ebene;


            // Westen
            if (deltaSpalte < 0 && deltaEbene == 0)
                track.W = true;

            // Nordwesten
            else if (deltaSpalte < 0 && deltaEbene < 0)
                track.NW = true;

            // Südwesten
            else if (deltaSpalte < 0 && deltaEbene > 0)
                track.SW = true;


            // Osten
            else if (deltaSpalte > 0 && deltaEbene == 0)
                track.O = true;

            // Nordosten
            else if (deltaSpalte > 0 && deltaEbene < 0)
                track.NO = true;

            // Südosten
            else if (deltaSpalte > 0 && deltaEbene > 0)
                track.SO = true;


            // Norden
            else if (deltaSpalte == 0 && deltaEbene < 0)
                track.N = true;

            // Süden
            else if (deltaSpalte == 0 && deltaEbene > 0)
                track.S = true;
        }

        public static TrackControlGeneric ErzeugeTrackControl(BlockSegment blockSeg, List<AbschnittPosition> positionen)
        {
            var track = new TrackControlGeneric
            {
                Name = blockSeg.Name,
                IstStoerung = false,
                IstBelegt = !blockSeg.IstFrei,
                IstEndstueck = blockSeg.BlocksNext.Count == 0 || blockSeg.BlocksPrevious.Count == 0,
                ZugFaehrtRueckwaerts = blockSeg.Train?.Richtung.RichtungTyp == BewegungsRichtungTyp.VORWÄRTS,
                ZugName = blockSeg.Train?.Name
            };

            var eigenePosition = positionen.First(x => x.BlockSeg == blockSeg);

            // Vorgänger untersuchen
            foreach (var vorgaenger in blockSeg.BlocksPrevious)
            {
                var vorgaengerPosition = positionen.FirstOrDefault(x => x.BlockSeg == vorgaenger);
                if (vorgaengerPosition != null)
                {
                    SetzeVerbindung(track, eigenePosition, vorgaengerPosition);
                }
                else
                {
                    int i = 0;
                }

            }

            // Nachfolger untersuchen
            foreach (var nachfolger in blockSeg.BlocksNext)
            {
                var nachfolgerPosition = positionen.FirstOrDefault(x => x.BlockSeg == nachfolger);
                if (nachfolgerPosition != null)
                {
                    SetzeVerbindung(track, eigenePosition, nachfolgerPosition);
                }
                else
                {
                    int i = 0;
                }
            }

            return track;
        }
    }
}
