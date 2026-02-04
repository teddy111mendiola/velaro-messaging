import React from "react";
import useApi from "@/hooks/useApi";
import useAuth from "@/hooks/useAuth";

interface FormValues {
  currentPassword: string;
  newPassword: string;
  repeatNewPassword: string;
}

export default function ChangePassword() {
  const [serverErrors, setServerErrors] = React.useState<string[]>([]);
  const [submitting, setSubmitting] = React.useState(false);
  const [showSuccess, setShowSuccess] = React.useState(false);

  const api = useApi();
  const auth = useAuth();
  //const tenant = useTenant();
  const userId = auth.profile.velaroUserId;
  const siteId = 0;

  const handleSubmit = React.useCallback(
    async (values: FormValues) => {
      setSubmitting(true);

      try {
        const response = await api.main.put(
          `${siteId}/Account/ChangePassword`,
          {
            userId,
            currentPassword: values.currentPassword,
            newPassword: values.newPassword
          }
        );

        setShowSuccess(false);

        if (response.ok) {
          const data = await response.json();

          if (data.Succeeded) {
            setServerErrors([]);
            setShowSuccess(true);
          } else {
            setServerErrors(data.Errors);
          }
        } else {
          setServerErrors(["An unexpected error occurred"]);
        }
      } catch (err) {
        console.error(err);
        setServerErrors(["An unexpected error occurred"]);
      }

      setSubmitting(false);
    },
    [api.main, siteId, userId]
  );

  return <div>not implemened.</div>;

  // return (
  //   <div className="shadow p-4 bg-stone-100 max-w-sm mx-auto mt-12">
  //     <form noValidate onSubmit={handleSubmit}>
  //       <div>
  //         {showSuccess && (
  //           <div className="bg-green text-white p-2 mb-3">
  //             Your password has been updated.
  //           </div>
  //         )}
  //         {serverErrors.length > 0 && (
  //           <div className="bg-crimson-red-500 text-white p-2 mb-3">
  //             {serverErrors.map((msg, index) => (
  //               <div key={index}>{msg}</div>
  //             ))}
  //           </div>
  //         )}
  //         <div className="pb-3">
  //           <label className="block pb-1">Current password</label>
  //           <input
  //             className="input w-full"
  //             type="password"
  //             name="currentPassword"
  //             value={values.currentPassword}
  //             onChange={handleChange}
  //           />
  //           <span className="block text-crimson-red-600">{errors.currentPassword}</span>
  //         </div>
  //         <div className="pb-3">
  //           <label className="block pb-1">New password</label>
  //           <input
  //             className="input w-full"
  //             type="password"
  //             name="newPassword"
  //             value={values.newPassword}
  //             onChange={handleChange}
  //           />
  //           <span className="block text-crimson-red-600">{errors.newPassword}</span>
  //         </div>
  //         <div className="pb-3">
  //           <label className="block pb-1">Repeat new password</label>
  //           <input
  //             className="input w-full"
  //             type="password"
  //             name="repeatNewPassword"
  //             value={values.repeatNewPassword}
  //             onChange={handleChange}
  //           />
  //           <span className="block text-crimson-red-600">
  //             {errors.repeatNewPassword}
  //           </span>
  //         </div>
  //       </div>
  //       <div className="flex pt-2">
  //         <button
  //           type="submit"
  //           className="btn-green ml-auto"
  //           disabled={submitting}
  //         >
  //           {submitting && "Changing Password..."}
  //           {!submitting && "Change Password"}
  //         </button>
  //       </div>
  //     </form>
  //   </div>
  // );
}
