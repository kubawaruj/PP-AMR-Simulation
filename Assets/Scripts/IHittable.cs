/* Interface for colliding with an object
 * Will be used for:
 * - collisions with objects: stands, amrs, palletes
 * - entering zones: load and deposit zones
 * Hit will return the HitData Object which contains the type and points 
 */

public interface IHittable
{   HitData Hit();
}
