using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _baseForce = 200f;
    [SerializeField] private float _baseRadius = 2f;

    public void BlowUpFromList(Vector3 position, List<Cube> cubes)
    {
        BlowUpFromList(position, cubes, _baseForce, _baseRadius);
    }
    
    public void BlowUpFromList(Vector3 position, List<Cube> cubes, float force, float radius)
    {
        foreach (Cube cube in cubes)
        {
            if (cube == null)
                continue;
            
            Rigidbody rigidbody = cube.GetRigidbody();
            rigidbody.AddExplosionForce(force, position, radius);
        }
    }
    
    public void BlowUpFromTargetCube(Cube cubeTarget)
    {
        CalculateForceAndRadius(cubeTarget, out float force, out float radius);

        List<Cube> explodableCubes = GetExplodableCubes(cubeTarget.transform.position, radius);

        BlowUpFromList(cubeTarget.transform.position, explodableCubes, force, radius);
    }
    
    private List<Cube> GetExplodableCubes(Vector3 position, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius);

        List<Cube> cubes = new List<Cube>();

        foreach (Collider hit in hits)
        {
            Cube cube = hit.GetComponent<Cube>();
            cubes.Add(cube);
        } 
        
        return cubes;
    }
    
    private void CalculateForceAndRadius(Cube cube, out float force, out float radius)
    {
        float scale = cube.transform.localScale.x;
        force = _baseForce / scale;
        radius = _baseRadius / scale;
    }
}
