using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Road coordinates are local to each district, before fitting its model to the grid.
    public enum VillageExit { West, North, East, South }

    public readonly struct VillageRoute
    {
        const float BridgeX = -13.38083f;
        readonly Vector3 junction;
        readonly float lane, corner;
        readonly int tier;

        public readonly VillageExit From, To;
        public readonly float Length;
        readonly Vector3 incoming, outgoing, center;
        readonly float approach, turnEnd, radius;

        static float Reach(VillageExit arm, Vector3 crossing, Vector4 edges) => arm switch
        {
            VillageExit.West => crossing.x - edges.x,
            VillageExit.North => edges.y - crossing.z,
            VillageExit.East => edges.z - crossing.x,
            VillageExit.South => crossing.z - edges.w,
            _ => throw new ArgumentOutOfRangeException(nameof(arm))
        };

        static Vector3 Direction(VillageExit arm) => arm switch
        {
            VillageExit.West => Vector3.left,
            VillageExit.North => Vector3.forward,
            VillageExit.East => Vector3.right,
            VillageExit.South => Vector3.back,
            _ => throw new ArgumentOutOfRangeException(nameof(arm))
        };

        static Vector3 Left(Vector3 forward) => new(-forward.z, 0, forward.x);

        // Street centres measured in the district mesh. Duplicate entries give
        // the avenues closest to the office more traffic than the outer streets.
        static readonly float[] TownX = { -15, 15 }, TownZ = { -15.8f, 14.75f };
        static readonly float[] RiverX = { -47.5f, 19.5f, 44.5f }, RiverZ = { -19.5f, 22.5f };
        static readonly float[] CityX = { -105, -61, 26, 69, 118, -61, 26, 26, 69 };
        static readonly float[] CityZ = { -96, -64, -29, 28, 64, 108, -29, -29, -29, 28, 28 };
        static readonly float[] Tokyo = { -135, -45, 45, 135, -45, 45, -45, 45 };

        internal static VillageRoute Draw(int tier, System.Random random)
        {
            var (xs, zs) = tier switch
            {
                2 => (TownX, TownZ),
                3 => (RiverX, RiverZ),
                4 => (CityX, CityZ),
                5 => (Tokyo, Tokyo),
                _ => throw new ArgumentOutOfRangeException(nameof(tier))
            };
            var crossing = new Vector2(xs[random.Next(xs.Length)], zs[random.Next(zs.Length)]);
            int from = random.Next(4);
            bool turn = random.Next(tier >= 4 ? 8 : 2) == 0;
            int to = (from + (turn ? 1 + random.Next(2) * 2 : 2)) % 4;
            // Turn from the inner lane. Additional lanes carry through traffic.
            int lanes = tier == 5 ? 3 : tier == 4 && from % 2 == 0 && crossing.y == -29 ? 2 : 1;
            return new VillageRoute((VillageExit)from, (VillageExit)to, tier, crossing, turn ? 0 : random.Next(lanes));
        }

        public VillageRoute(VillageExit from, VillageExit to, int tier = 1)
            : this(from, to, tier, null, 0) { }

        VillageRoute(VillageExit from, VillageExit to, int tier, Vector2? crossing, int laneIndex)
        {
            if (from == to) throw new ArgumentException("Village traffic cannot U-turn.");
            this.tier = tier;
            // Signed lateral offset, turning distance, road ends W/N/E/S.
            // Tokyo arrows point north on the east half and east on the south half.
            Vector4 edges;
            (junction, lane, corner, edges) = tier switch
            {
                1 => (new Vector3(13.39f, 0, -12.6f), .65f, 3f, new Vector4(-44, 39, 38, -41)),
                2 => (new Vector3(15, -.137f, -15.8f), 1.55f, 5f, new Vector4(-44, 44, 44, -44)),
                3 => (new Vector3(19.5f, .023f, -19.5f), 1.8f, 5.5f, new Vector4(-82, 82, 82, -82)),
                4 => (new Vector3(26, .11f, -29), 1.9f, 8f, new Vector4(-168, 163, 168, -163)),
                5 => (new Vector3(45, .045f, -45), -1.87f - 3.429f * laneIndex, 13f, new Vector4(-320, 320, 320, -320)),
                _ => throw new ArgumentOutOfRangeException(nameof(tier))
            };
            if (crossing.HasValue)
                junction = new Vector3(crossing.Value.x, junction.y, crossing.Value.y);
            From = from;
            To = to;
            incoming = -Direction(from);
            outgoing = Direction(to);
            if (tier == 4 && junction.z == -29 && (incoming.x != 0 || outgoing.x != 0))
                lane = laneIndex == 0 ? 1.7f : 4.88f;
            approach = Reach(from, junction, edges) - corner;
            // A quarter circle joins the two lanes at their tangent points.
            center = junction + (outgoing - incoming) * corner;
            radius = corner - lane * Vector3.Dot(Left(incoming), outgoing);
            turnEnd = approach + (incoming == outgoing ? 2 * corner : radius * Mathf.PI * .5f);
            Length = turnEnd + Reach(to, junction, edges) - corner;
        }

        // Reserve the junction through the turn and a vehicle length beyond it.
        // The outgoing road stays reserved in both directions until despawn.
        public bool Blocks(float distance, VillageRoute next, float vehicleLength = 5) =>
            distance < turnEnd + Mathf.Max(5, vehicleLength) || To == next.From || To == next.To;

        // Ease the changes in slope at the bends outside the village.
        static float Bend(float d) => d <= -2 ? 0 : d >= 2 ? d : (d + 2) * (d + 2) / 8;

        Vector3 Road(Vector3 point, Vector3 forward)
        {
            if (tier != 1) return point + lane * Left(forward);
            if (forward.x != 0)
            {
                point.z -= Bend(point.x - 35) * (3.4f / 12) + Bend(-38 - point.x) * (.4f / 17);
                // Match the bridge deck and its two sloping approach slabs.
                float edge = Mathf.Abs(point.x - BridgeX);
                point.y = Mathf.Lerp(.159f, -.085f, (edge - 3.14f) / 1.36f);
            }
            else
            {
                point.x += .29f * Bend(point.z - 25) + (7f / 15 - .29f) * Bend(point.z - 34)
                         + (4.61f / 39) * Bend(-39 - point.z);
                point.y = -.083f;
            }
            return point + lane * Left(forward);
        }

        Vector3 Point(float distance)
        {
            if (distance <= approach)
                return Road(junction + incoming * (distance - approach - corner), incoming);
            if (distance >= turnEnd)
                return Road(junction + outgoing * (distance - turnEnd + corner), outgoing);

            Vector3 p;
            if (incoming == outgoing)
                p = junction + incoming * (distance - approach - corner) + lane * Left(incoming);
            else
            {
                float angle = (distance - approach) / radius;
                p = center + radius * (incoming * Mathf.Sin(angle) - outgoing * Mathf.Cos(angle));
            }
            if (tier == 1) p.y = -.083f;
            return p;
        }

        // Predict separation once at entry, over the shared lifetime of the trips.
        // Straight runs are exact. Each turn is bounded by three 30 degree chords
        // padded by a metre (maximum arc deviation is under 0.6 m).
        float SegmentEnd(int segment)
        {
            if (incoming == outgoing || segment >= 4) return Length;
            return Mathf.Lerp(approach, turnEnd, segment / 3f);
        }

        public bool Conflicts(float d, float speed, VillageRoute other, float next, float otherSpeed, float gap)
        {
            Vector3 relative = Point(d) - other.Point(next);
            // Each path has at most five pieces. Advance by index so rounding
            // at a tangent or chord endpoint can never repeat a segment.
            int i = 0, j = 0;
            while (i < 5 && j < 5 && d < Length && next < other.Length)
            {
                float end = SegmentEnd(i), otherEnd = other.SegmentEnd(j);
                if (end <= d) { i++; continue; }
                if (otherEnd <= next) { j++; continue; }
                var direction = i == 0 ? incoming : outgoing;
                var otherDirection = j == 0 ? other.incoming : other.outgoing;
                float pad = i > 0 && i < 4 ? 1 : 0;
                float otherPad = j > 0 && j < 4 ? 1 : 0;
                float a = (end - d) / speed, b = (otherEnd - next) / otherSpeed;
                if (a <= b) { d = end; i++; } else d += b * speed;
                if (b <= a) { next = otherEnd; j++; } else next += a * otherSpeed;
                Vector3 last = Point(d) - other.Point(next);
                Vector3 delta = last - relative;
                float t = Mathf.Clamp01(-Vector3.Dot(relative, delta) / Mathf.Max(.000001f, delta.sqrMagnitude));
                float clearance = gap + pad + otherPad;
                if ((relative + t * delta).sqrMagnitude < clearance * clearance)
                {
                    // Side by side is safe in separate parallel lanes, even for buses.
                    bool adjacent = pad + otherPad == 0 && direction.x * otherDirection.z == direction.z * otherDirection.x
                        && Mathf.Abs(Vector3.Dot(relative, Left(direction))) >= 3.05f;
                    if (!adjacent) return true;
                }
                relative = last;
            }
            return false;
        }

        public Pose PoseAt(float distance, float wheelbase)
        {
            var rear = Point(distance - wheelbase * .5f);
            var front = Point(distance + wheelbase * .5f);
            var position = Point(distance);
            // Keep both axles on the ramp while cresting the bridge.
            position.y = (rear.y + front.y) * .5f + .006f;
            return new Pose(position, Quaternion.LookRotation(front - rear));
        }
    }
}
