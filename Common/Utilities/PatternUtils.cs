using Microsoft.Xna.Framework;
using System;
namespace UnboundReverie.Common.Utilities
{
    /// <summary>
    /// Clase de utilidades para patrones de movimiento y disparo, incluyendo funciones para calcular direcciones radiales, tangenciales y velocidades orbitales
    /// </summary>
    public static class PatternUtils
    {

        /// <summary>
        /// Calcula un vector unitario a partir de un ángulo en radianes
        /// </summary>
        /// <param name="angle">Ángulo en radianes</param>
        /// <returns>Vector unitario</returns>
        public static Vector2 FromAngle(float angle)
        {
            return new Vector2(
                MathF.Cos(angle),
                MathF.Sin(angle)
            );
        }

        /// <summary>
        /// Calcula la dirección radial de un proyectil basado en su índice y el número total de proyectiles, con una rotación opcional
        /// </summary>
        /// <param name="index">Índice del proyectil</param>
        /// <param name="count">Número total de proyectiles</param>
        /// <param name="rotation">Rotación opcional en radianes</param>
        /// <returns>Vector radial</returns>
        public static Vector2 RadialDirection(
            int index,
            int count,
            float rotation = 0f)
        {
            float angle =
                rotation +
                MathHelper.TwoPi * index / count;

            return FromAngle(angle);
        }

        /// <summary>
        /// Calcula un vector tangencial a partir de un vector radial dado, útil para movimientos orbitales
        /// </summary>
        /// <param name="radial">Vector radial</param>
        /// <returns>Vector tangencial</returns>
        public static Vector2 Tangential(Vector2 radial)
        {
            return new Vector2(
                -radial.Y,
                radial.X
            );
        }

        /// <summary>
        /// Calcula la velocidad orbital de un proyectil basado en su vector radial, velocidad radial y velocidad tangencial, combinando ambos componentes para obtener la velocidad final
        /// </summary>
        /// <param name="radial">Vector radial</param>
        /// <param name="radialSpeed">Velocidad radial</param>
        /// <param name="tangentialSpeed">Velocidad tangencial</param>
        /// <returns>Vector de velocidad orbital</returns>
        public static Vector2 OrbitVelocity(
            Vector2 radial,
            float radialSpeed,
            float tangentialSpeed)
        {
            Vector2 tangent =
                Tangential(radial);

            return
                radial * radialSpeed +
                tangent * tangentialSpeed;
        }

        /// <summary>
        /// Calcula la posición de un punto en un círculo dado un centro, radio y ángulo, útil para generar patrones circulares de proyectiles
        /// </summary>
        /// <param name="center">Centro del círculo</param>
        /// <param name="radius">Radio del círculo</param>
        /// <param name="angle">Ángulo en radianes</param>
        /// <returns>Posición del punto en el círculo</returns>
        public static Vector2 PointOnCircle(
            Vector2 center,
            float radius,
            float angle)
        {
            return center +
                   FromAngle(angle) * 
                   radius;
        }

        /// <summary>
        /// Calcula el desplazamiento angular de un proyectil basado en el tiempo del ciclo y las fases de expansión, órbita y colapso,<br/>
        /// ajustando la velocidad angular según la fase actual y aplicando un multiplicador de velocidad para la fase de renacimiento.
        /// </summary>
        /// <param name="cycleTime">Tiempo que dura un ciclo</param>
        /// <param name="expansionEnd">Tiempo cuando termina la expansión</param>
        /// <param name="orbitEnd">Tiempo de cuando termina la órbita</param>
        /// <param name="collapseEnd">Tiempo de cuando termina el colapso</param>
        /// <param name="expansionAngularSpeed">Velocidad angular de la expansión</param>
        /// <param name="orbitAngularSpeed">Velocidad angular de la órbita</param>
        /// <param name="collapseAngularSpeed">Velocidad angular del colapso</param>
        /// <param name="rebirthSpeedMultiplier">Multiplicador de velocidad para la fase de renacimiento/alterada</param>
        /// <returns></returns>
        public static float GetAngularDisplacement(
            float cycleTime,
            float expansionEnd,
            float orbitEnd,
            float collapseEnd,
            float expansionAngularSpeed,
            float orbitAngularSpeed,
            float collapseAngularSpeed, 
            float rebirthSpeedMultiplier)
        {
            if (cycleTime < expansionEnd)
            {
                return expansionAngularSpeed * cycleTime;
            }

            if (cycleTime < orbitEnd)
            {
                float expansionAngle =
                    expansionAngularSpeed * expansionEnd;

                return
                    expansionAngle +
                    orbitAngularSpeed *
                    (cycleTime - expansionEnd);
            }

            if (cycleTime < collapseEnd)
            {
                float expansionAngle =
                    expansionAngularSpeed * expansionEnd;

                float orbitAngle =
                    orbitAngularSpeed *
                    (orbitEnd - expansionEnd);

                return
                    expansionAngle +
                    orbitAngle +
                    collapseAngularSpeed *
                    (cycleTime - orbitEnd);
            }

            float expansionAngleFinal =
                expansionAngularSpeed * expansionEnd    ;

            float orbitAngleFinal =
                orbitAngularSpeed *
                (orbitEnd - expansionEnd);

            float collapseAngle =
                collapseAngularSpeed *
                (collapseEnd - orbitEnd);

            float rebirthAngularSpeed =
                expansionAngularSpeed * rebirthSpeedMultiplier;

            return
                expansionAngleFinal +
                orbitAngleFinal +
                collapseAngle +
                rebirthAngularSpeed *
                (cycleTime - collapseEnd);
        }
    }
}