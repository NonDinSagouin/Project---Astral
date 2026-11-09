using UnityEngine;
using System.Collections.Generic;

using Core;
using Core.Event;

namespace Gameplay.Combat
{
    public class Movement : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float maxSpeed = 1.25f;
        
        [SerializeField] private int energy;
        [SerializeField] private int maxEnergy;
        [SerializeField] private int maxMovement = 5;

        public int MaxMovement => maxMovement;
        public int Energy => energy;
        public int MaxEnergy => maxEnergy;
        public int AvailableMovement => Mathf.Min(maxMovement, Mathf.Max(0, energy));

        void OnDestroy()
        {
            LeanTween.cancel(gameObject);
        }

        /// <summary>
        /// Déplace l'objet le long d'un chemin défini par une lis  te de positions.
        /// </summary>
        /// <param name="positions">La liste des positions formant le chemin.</param>
        public void MoveToPath(IReadOnlyList<Vector3> positions)
        {
            LeanTween.cancel(gameObject);
            if (positions == null || positions.Count == 0)
                return;

            if (maxSpeed < Mathf.Epsilon)
                return;

            MoveToPathSegment(positions, 0);
        }

        private void MoveToPathSegment(IReadOnlyList<Vector3> positions, int index)
        {
            if (index >= positions.Count || energy <= 0)
                return;

            Vector3 target = positions[index];
            float segmentDistance = Vector3.Distance(transform.position, target);
            if (segmentDistance < Mathf.Epsilon)
            {
                MoveToPathSegment(positions, index + 1);
                return;
            }

            energy--;
            float segmentDuration = segmentDistance / maxSpeed;
            LeanTween.move(gameObject, target, segmentDuration)
                .setOnComplete(() =>
                {
                    EventBus.Publish(new OnOccupantCellMoveEvent(transform.position, target));
                    MoveToPathSegment(positions, index + 1);
                });
        }
        
    }
}
