using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._Scripts
{
    public class AutoDespawn : MonoBehaviour
    {
        [SerializeField] private float mTimeToDespawn = 3;
        private float timer = 0;

        private void OnEnable()
        {
            timer = 0;
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= mTimeToDespawn) 
            {
                PoolingObject.Instance.Return(gameObject);
            }
        }
    }
}
