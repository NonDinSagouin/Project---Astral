namespace Core.Event
{
    /// <summary>
    /// Classe d'événement représentant l'événement OnOccupantCellMove.
    /// Cet événement est déclenché quand un occupant change de cellule.
    /// </summary>
    public readonly struct OnOccupantCellMoveEvent
    {
        public object OldCell { get; }
        public object NewCell { get; }

        public OnOccupantCellMoveEvent(object oldCell, object newCell)
        {
            OldCell = oldCell;
            NewCell = newCell;
        }
    }
}
    