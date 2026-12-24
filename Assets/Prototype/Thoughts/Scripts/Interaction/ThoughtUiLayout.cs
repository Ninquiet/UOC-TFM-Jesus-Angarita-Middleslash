using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtUiLayout
    {
        readonly ThoughtSession session;
        readonly Camera view;
        public float Scale => Mathf.Clamp(Screen.height / 900f, .65f, 1.6f);
        public float Opening { get; set; }
        float Unfolded => Mathf.SmoothStep(0, 1, Opening);
        public float Radius => Mathf.Min(session.settings.wheelRadius * Scale, Screen.height * .36f);
        public float MindRadius => Mathf.Max(Radius * 1.6f, Mathf.Min(session.settings.mindRadius * Scale, Screen.width * .42f));
        public float CardRadius => session.settings.iconRadius * Scale;
        const float NotebookSize = 1.25f;
        public float RadiusOf(ThoughtToken token)
        {
            float size = Mathf.Min(session.settings.maximumSize, 1 + session.settings.sizePerUse * (token.Bulk - 1));
            return CardRadius * (token.Location == ThoughtLocation.Notebook ? Mathf.Min(NotebookSize, size) : size);
        }
        int SlotsPerPage => Mathf.Max(1, (session.growth.notebookCapacity + 1) / 2);
        float NotebookHeight => 116 * Scale;
        float NotebookTop => Screen.height - NotebookHeight - 16 * Scale;
        public bool NotebookOpen => Opening > .6f;
        public Rect Notebook
        {
            get
            {
                float width = Mathf.Lerp(130, SlotsPerPage * 2 * 128 + 12, Unfolded) * Scale;
                float peek = session.Inventory.Count(ThoughtLocation.Notebook) > 0 ? 10 * Scale : -20 * Scale;
                return new Rect((Screen.width - width) * .5f, Mathf.Lerp(Screen.height - peek, NotebookTop, Unfolded), width, NotebookHeight);
            }
        }
        public Rect MessageArea => new Rect(20, Mathf.Min(Screen.height, Notebook.y - 18 * Scale) - 36 * Scale, Screen.width - 40, 30 * Scale);
        public Vector2 Center
        {
            get
            {
                Vector3 screen = view.WorldToScreenPoint(session.actions.transform.position + Vector3.up);
                float margin = Radius * 1.35f + 20 * Scale;
                float lowest = Mathf.Lerp(Screen.height - margin, NotebookTop - Radius - 92 * Scale, Unfolded);
                return new Vector2(Mathf.Clamp(screen.x, margin, Mathf.Max(margin, Screen.width - margin)),
                    Mathf.Clamp(Screen.height - screen.y, Mathf.Min(margin, lowest), lowest));
            }
        }
        public ThoughtUiLayout(ThoughtSession owner, Camera camera) { session = owner; view = camera; }
        public Rect ReviewPrompt
        {
            get
            {
                Vector3 point = view.WorldToScreenPoint(session.actions.transform.position + Vector3.up * 2.6f);
                return new Rect(point.x - 70 * Scale, Screen.height - point.y - 14 * Scale, 140 * Scale, 28 * Scale);
            }
        }
        public Rect ModeLabel => new Rect(Center.x - 80 * Scale, Center.y + 84 * Scale, 160 * Scale, 42 * Scale);
        public Rect NotebookSlot(int slot)
        {
            Rect book = Notebook;
            float width = book.width / (SlotsPerPage * 2);
            return new Rect(book.x + slot * width, book.y, width, book.height);
        }
        public Vector2 NotebookIcon(int slot) => new Vector2(NotebookSlot(slot).center.x, Notebook.y + 48 * Scale);
        public Rect NotebookCaption(int slot)
        {
            Rect area = NotebookSlot(slot);
            return new Rect(area.x, area.y + 80 * Scale, area.width, 26 * Scale);
        }
        public Rect EnergyPanel(int capacity) => new Rect(16 * Scale, 16 * Scale, (62 + Mathf.Max(3, capacity) * 27) * Scale, 74 * Scale);
        public Vector2 EnergyCell(int cell, int count)
        {
            Rect panel = EnergyPanel(count);
            return new Vector2(panel.x + (44 + cell * 27) * Scale, panel.y + 48 * Scale);
        }
        public Vector2 Project(Vector3 world)
        {
            Vector3 screen = view.WorldToScreenPoint(world);
            return new Vector2(screen.x, Screen.height - screen.y);
        }
        public float Angle(Vector2 point) => Mathf.Repeat(Mathf.Atan2(Center.y - point.y, point.x - Center.x) * Mathf.Rad2Deg, 360);
        public Vector2 WheelPosition(float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            return Center + new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians)) * Radius;
        }
        public Vector2 Position(ThoughtToken token)
        {
            float settled = Mathf.SmoothStep(0, 1, token.Settling);
            if (token.Location == ThoughtLocation.Wheel)
                return WheelPosition(Mathf.LerpAngle(token.ArrivalAngle, token.Angle, settled));
            if (token.Location == ThoughtLocation.Traveling)
                return TravelPosition(token, token.Flight);
            if (token.Location == ThoughtLocation.Notebook)
            {
                int slot = 0;
                foreach (var other in session.Inventory.Tokens)
                {
                    if (other.Location != ThoughtLocation.Notebook) continue;
                    if (other == token) return NotebookIcon(slot);
                    slot++;
                }
            }
            if (token.Kicked) return KickPosition(token, token.KickFlight);
            if (token.Expelled) return Vector2.Lerp(WheelPosition(token.Angle), OblivionPosition(token.Angle), settled);
            return Center + (WheelPosition(token.Angle) - Center) * token.Distance;
        }
        Vector2 OblivionPosition(float angle)
        {
            Vector2 center = Center;
            float margin = CardRadius * 2.2f;
            float distance = MindRadius + CardRadius * 2;
            float y = Mathf.Clamp(-Mathf.Sin(angle * Mathf.Deg2Rad) * distance, margin - center.y, Screen.height - margin - center.y);
            float x = Mathf.Sqrt(Mathf.Max(0, distance * distance - y * y));
            bool toRight = Mathf.Cos(angle * Mathf.Deg2Rad) >= 0 && center.x + x <= Screen.width - CardRadius;
            return center + new Vector2(toRight ? x : -x, y);
        }
        public Vector2 KickPosition(ThoughtToken token, float flight)
        {
            Vector2 start = Center + token.KickOrigin * Radius;
            var corner = new Vector2(token.KickOrigin.x >= 0 ? Screen.width : 0, token.KickOrigin.y > 0 ? Screen.height : 0);
            corner = Vector2.MoveTowards(corner, Center, 34 * Scale);
            Vector2 crest = Vector2.Lerp(start, corner, .45f) + Vector2.down * 120 * Scale;
            float advance = 1 - Mathf.Pow(1 - Mathf.Clamp01(flight), 1.7f);
            return Vector2.Lerp(Vector2.Lerp(start, crest, advance), Vector2.Lerp(crest, corner, advance), advance);
        }
        public Vector2 TravelPosition(ThoughtToken token, float progress)
        {
            Vector2 start = token.HasWorldSource ? Project(token.SourcePosition) :
                new Vector2(token.Position.x * Screen.width, token.Position.y * Screen.height);
            start = Center + Vector2.ClampMagnitude(start - Center, MindRadius);
            Vector2 end = WheelPosition(token.Contender == null ? token.Angle : Mathf.LerpAngle(token.Angle, token.Contender.Angle,
                Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, .85f, token.Flight))));
            Vector2 rise = Vector2.Lerp(start, end, .25f) + Vector2.down * 110 * Scale;
            float advance = Mathf.Lerp(progress, progress * progress, .6f);
            float sway = Mathf.Sin(progress * Mathf.PI) * Mathf.Sin(progress * 9 + token.Id) * 9 * Scale;
            return Vector2.Lerp(Vector2.Lerp(start, rise, advance), Vector2.Lerp(rise, end, advance), advance) + Vector2.right * sway;
        }
        public ThoughtToken Hit(Vector2 pointer, ThoughtToken except = null)
        {
            ThoughtToken result = null;
            float nearest = float.MaxValue;
            foreach (var token in session.Inventory.Tokens)
            {
                if (token == except || token.Kicked || token.Location == ThoughtLocation.Gone || token.Location == ThoughtLocation.Traveling) continue;
                float distance = (Position(token) - pointer).sqrMagnitude;
                float reach = RadiusOf(token) + 10 * Scale;
                if (distance <= reach * reach && distance < nearest) { result = token; nearest = distance; }
            }
            return result;
        }
        public bool InWheel(Vector2 point) => Vector2.Distance(point, Center) <= Radius + 30 * Scale;
        public bool InMind(Vector2 point) => Vector2.Distance(point, Center) <= MindRadius;
        public float Distance(Vector2 point) => Vector2.Distance(point, Center) / Radius;
    }
}
