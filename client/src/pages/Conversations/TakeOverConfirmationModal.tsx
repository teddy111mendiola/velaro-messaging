import {
  AlertTriangle,
  IconClose1,
  Modal,
  ModalBody,
  ModalFooter,
  PrimaryBlueButton,
  SecondaryBlueButton
} from "@velaro/velaro-component-lib";
import React from "react";

interface Props {
  onClose: () => void;
  onTakeOver: () => void;
}

export default function TakeOverConfirmationModal(props: Props) {
  return (
    <Modal show={true}>
      <div className="modal-header rounded-t ">
        <div className="mb-4 text-lg font-medium flex justify-between">
          <div className="flex items-center">
            <AlertTriangle className="text-crimson-red-500" />
            <div className="ml-2">Reassign Conversation</div>
          </div>
          <button onClick={() => props.onClose()}>
            <IconClose1 />
          </button>
        </div>
      </div>
      <ModalBody>
        <div className="text-sm text-slate-800 text-center justify-start">
          Are you sure you want to take over this conversation? The previous
          assignee will be notified, and you’ll become the active responder.
        </div>
      </ModalBody>
      <ModalFooter>
        <div className="flex justify-center gap-4 my-6">
          <SecondaryBlueButton label="Cancel" onClick={() => props.onClose()} />
          <PrimaryBlueButton
            label="Take Over"
            onClick={() => props.onTakeOver()}
          />
        </div>
      </ModalFooter>
    </Modal>
  );
}
