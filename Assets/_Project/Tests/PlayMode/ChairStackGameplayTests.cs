#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class CarnitaCampaignTests
    {
        [UnityTest]
        public IEnumerator StackGroupsAcceptReverseOrderAndAdvanceFiveNestedSlots()
        {
            yield return EnterPatio();
            FurnitureStack[] stacks = Object.FindObjectsByType<FurnitureStack>().OrderBy(item => item.Identifier).ToArray();
            Assert.That(stacks, Has.Length.EqualTo(4));
            foreach (FurnitureStack stack in stacks)
            {
                Assert.That(stack.Capacity, Is.EqualTo(5));
                int index = 0;
                foreach (CarryableFurniture chair in stack.Members.Reverse())
                {
                    Assert.That(chair.Interact(), Is.True);
                    Assert.That(Vector3.Distance(chair.Destination.position, stack.transform.TransformPoint(stack.SlotOffset * index)), Is.LessThan(.0001f));
                    ApproachStackDestination(chair); yield return null;
                    Assert.That(chair.IsPlaced,Is.False);
                    inputs.Press(Keyboard.current.eKey); yield return null; inputs.Release(Keyboard.current.eKey); yield return null;
                    Assert.That(stack.Placed, Is.EqualTo(++index));
                    Assert.That(chair.IsPlaced, Is.True);
                    Assert.That(chair.transform.localScale, Is.EqualTo(Vector3.one * 1.4f));
                    Assert.That(chair.GetComponent<Collider>().enabled, Is.True);
                    Assert.That(chair.Interact(), Is.False);
                }
                Assert.That(stack.Members.All(item => !stack.CanAccept(item)), Is.True);
                Assert.That(stack.CanAccept(Object.FindObjectsByType<CarryableFurniture>().First(item => item.Stack == null)), Is.False);
            }
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed, Is.EqualTo(20));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().IsCompleted, Is.False);
        }

        [UnityTest]
        public IEnumerator DropKeepsTheWorldSizeAndStackCapacityWhileHeldChairIsLarger()
        {
            yield return EnterPatio();
            CarryableFurniture chair = Object.FindObjectsByType<FurnitureStack>()[0].Members[3];
            Vector3 dropPoint=player.transform.position;
            Approach(chair); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True);
            Assert.That(Vector3.Distance(chair.transform.localScale, Vector3.one * (1.4f * .82f)), Is.LessThan(.0001f));
            Assert.That(Vector3.Distance(chair.transform.localPosition, new Vector3(.55f, -.95f, 1.15f)), Is.LessThan(.0001f));
            Assert.That(Quaternion.Angle(chair.transform.localRotation, Quaternion.Euler(8f, 180f, -14f)), Is.LessThan(.01f));
            Assert.That(player.GetComponent<FurnitureCarryController>().Hint, Does.Contain(chair.Stack.DisplayName));
            Teleport(dropPoint); yield return null;
            inputs.Press(Keyboard.current.eKey); yield return null; inputs.Release(Keyboard.current.eKey); yield return null;
            Assert.That(Vector3.Distance(chair.transform.position,player.transform.position),Is.LessThan(2.5f));
            Assert.That(chair.GetComponent<Rigidbody>().isKinematic,Is.False);
            Assert.That(chair.transform.localScale, Is.EqualTo(Vector3.one * 1.4f));
            Assert.That(chair.Stack.Placed, Is.Zero);
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed, Is.Zero);
            Assert.That(chair.GetComponent<Collider>().enabled, Is.True);
            Assert.That(chair.MarkerTransform.gameObject.activeSelf, Is.False);
            yield return new WaitForSeconds(.35f);
            Assert.That(chair.Interact(),Is.True); yield return null;
            Assert.That(chair.GetComponent<Rigidbody>().isKinematic,Is.True);
            Assert.That(Vector3.Distance(chair.Destination.position,chair.Stack.transform.position),Is.LessThan(.001f));
            ApproachStackDestination(chair); yield return null;
            inputs.Press(Keyboard.current.eKey); yield return null; inputs.Release(Keyboard.current.eKey); yield return null;
            Assert.That(chair.IsPlaced,Is.True); Assert.That(chair.Stack.Placed,Is.EqualTo(1));
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.EqualTo(1));
        }

        private void ApproachStackDestination(CarryableFurniture chair)
        {
            FurnitureCarryController carry=player.GetComponent<FurnitureCarryController>();
            for(int x=-5;x<=5;x++) for(int z=-5;z<=5;z++)
            {
                Vector3 point=chair.Destination.position+new Vector3(x*.18f,0f,z*.18f); point.y=.035f;
                float distance=Vector3.Distance(point,chair.Destination.position);
                if(distance<.75f || distance>.98f || Physics.OverlapCapsule(point+Vector3.up*.3f,point+Vector3.up*1.5f,.3f).Any(item=>!item.transform.IsChildOf(player.transform))) continue;
                Teleport(point); player.GetComponentInChildren<Camera>().transform.LookAt(chair.Destination.position+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                if(carry.ReadyToPlace) return;
            }
            Assert.Fail("No se puede colocar con E desde el suelo: "+chair.Identifier);
        }

        [UnityTest]
        public IEnumerator StackIgnoresOnlyItsOwnPlacedChairsAndStillRejectsObjectsAndWalls()
        {
            yield return EnterPatio();
            FurnitureStack[] stacks = Object.FindObjectsByType<FurnitureStack>().OrderBy(item => item.Identifier).ToArray();
            CarryableFurniture bottom = stacks[0].Members[0]; Assert.That(bottom.Interact(), Is.True); Place(bottom);
            CarryableFurniture foreign = stacks[1].Members[0]; Assert.That(foreign.Interact(), Is.True); Place(foreign);
            CarryableFurniture carried = stacks[0].Members[1]; Assert.That(carried.Interact(), Is.True);
            Vector3 target = carried.Destination.position;
            Teleport(new Vector3(target.x + .9f, .035f, target.z));
            player.GetComponentInChildren<Camera>().transform.LookAt(target+Vector3.up*(carried.PlacementSize.y*.5f+.025f));
            Vector3 foreignPosition = foreign.transform.position; Quaternion foreignRotation = foreign.transform.rotation;
            foreign.transform.SetPositionAndRotation(target, carried.Destination.rotation); Physics.SyncTransforms();
            Assert.That(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent(), Is.False);
            foreign.transform.SetPositionAndRotation(foreignPosition, foreignRotation);
            CarryableFurniture unplaced = stacks[0].Members[2]; Vector3 start = unplaced.transform.position; Quaternion rotation = unplaced.transform.rotation;
            unplaced.transform.SetPositionAndRotation(target, carried.Destination.rotation); Physics.SyncTransforms();
            Assert.That(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent(), Is.False);
            unplaced.transform.SetPositionAndRotation(start, rotation);
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = target + new Vector3(.5f, 1f, 0f); wall.transform.localScale = new Vector3(.08f, 2f, 1.4f); Physics.SyncTransforms();
            Assert.That(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent(), Is.False);
            Object.Destroy(wall); yield return null;
            if (!carried.IsPlaced) Place(carried);
            Assert.That(stacks[0].Placed, Is.EqualTo(2));
            Assert.That(stacks[1].Placed, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator RestartClearsStacksAndFourFurnitureNeverCompletesTheNewObjective()
        {
            yield return EnterPatio();
            foreach (CarryableFurniture chair in Object.FindAnyObjectByType<FurnitureCounter>().Items.Where(item => item.Stack == null))
            { Assert.That(chair.Interact(), Is.True); Place(chair); }
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Progress.FurnitureDone, Is.EqualTo(4));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Progress.FurnitureTotal, Is.EqualTo(24));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().IsCompleted, Is.False);
            FurnitureStack stack = Object.FindObjectsByType<FurnitureStack>()[0];
            Assert.That(stack.Members[2].Interact(), Is.True); Place(stack.Members[2]);
            Assert.That(stack.Placed, Is.EqualTo(1));
            Object.FindAnyObjectByType<MissionSession>().Restart(); yield return null; yield return null; PreparePlayer();
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Total, Is.EqualTo(24));
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed, Is.Zero);
            Assert.That(Object.FindObjectsByType<FurnitureStack>().All(item => item.Placed == 0 && item.Capacity == 5), Is.True);
            Assert.That(session.Progress.Balance, Is.EqualTo(250)); Assert.That(session.Progress.IsCompleted("contrato-02"), Is.False);
        }
    }
}
#endif
