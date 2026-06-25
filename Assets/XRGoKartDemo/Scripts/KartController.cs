using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace XrGoKart
{
    public class KartController : MonoBehaviour
    {


        public SteeringWheel steeringWheel;

        public InputDevice device;
        private bool inReverse;

        public AudioSource audioSource;

        private void Start()
        {
            inReverse = false;
            TryGetRightHand();
        }

        public void TryGetRightHand()
        {
            var rightHandDevices = new List<UnityEngine.XR.InputDevice>();
            UnityEngine.XR.InputDevices.GetDevicesAtXRNode(UnityEngine.XR.XRNode.RightHand, rightHandDevices);
            if (rightHandDevices.Count > 0)
                device = rightHandDevices[0];
        }

        public void ReverseSwich()
        {
            inReverse = !inReverse;
        }

        public void GetInput()
        {
            //float m_verticalInput = 0.0f;
            if (device == null)
            {
                TryGetRightHand();
            }
            device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.trigger, out m_verticalInput);
            if (inReverse)
            {
                m_verticalInput = m_verticalInput * -1;
            }
            m_horizontalInput = steeringWheel.currentAngle;

            // m_horizontalInput = Input.GetAxis("Horizontal");
            //m_verticalInput = Input.GetAxis("Vertical");
        }

        private void Steer()
        {
            // m_steeringAngle = maxSteerAngle * m_horizontalInput;
            m_steeringAngle = m_horizontalInput;

            //only allow the wheels to go between 30 and -30 degrees
            if (m_steeringAngle > 14)
            {
                m_steeringAngle = 15;
            }
            else if (m_steeringAngle < -14)
            {
                m_steeringAngle = -15;

            }

            frontDriverW.steerAngle = m_steeringAngle;
            frontPassengerW.steerAngle = m_steeringAngle;
        }

        private void Accelerate()
        {
            frontDriverW.motorTorque = m_verticalInput * motorForce;
            frontPassengerW.motorTorque = m_verticalInput * motorForce;
        }

        private void UpdateWheelPoses()
        {
            UpdateWheelPose(frontDriverW, frontDriverT);
            UpdateWheelPose(frontPassengerW, frontPassengerT);
            UpdateWheelPose(rearDriverW, rearDriverT);
            UpdateWheelPose(rearPassengerW, rearPassengerT);
        }

        private void UpdateWheelPose(WheelCollider _collider, Transform _transform)
        {
            Vector3 _pos = _transform.position;
            Quaternion _quat = _transform.rotation;

            _collider.GetWorldPose(out _pos, out _quat);

            _transform.position = _pos;
            _transform.rotation = _quat;
        }

        private void FixedUpdate()
        {
            GetInput();
            Steer();
            Accelerate();
            UpdateWheelPoses();

            if (m_verticalInput > 0)
            {
                //Play the audio
                audioSource.Play();
            }
            else
            {
                audioSource.Stop();

                //stop the audio
            }
        }

        private float m_horizontalInput;
        private float m_verticalInput;
        private float m_steeringAngle;

        public WheelCollider frontDriverW, frontPassengerW;
        public WheelCollider rearDriverW, rearPassengerW;
        public Transform frontDriverT, frontPassengerT;
        public Transform rearDriverT, rearPassengerT;
        public float maxSteerAngle = 30;
        public float motorForce = 50;
    }

}
